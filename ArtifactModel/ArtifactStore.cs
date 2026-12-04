using Amazon.CloudFront;
using Amazon.CloudFront.Model;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.SecretsManager;
using Newtonsoft.Json;
using ScanPay.Utility.Model.AWS;
using System.Net;
using System.Text.RegularExpressions;
using DynamoDocument = Amazon.DynamoDBv2.DocumentModel.Document;

namespace ScanPay.Artifact.Model;

/// <summary>Shared content persistence and delivery over the existing Document metadata table.</summary>
public sealed class ArtifactStore : IDisposable
{
    public const string Table = "Document";
    private readonly IAmazonS3 s3;
    private readonly IAmazonDynamoDB db;
    private readonly IAmazonCloudFront cloudFront;
    private readonly IAmazonSecretsManager secrets;
    private readonly ILambdaContext? context;
    private readonly bool ownsClients;
    private static readonly HttpClient Http = new(new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false }) { Timeout = TimeSpan.FromSeconds(20) };
    public ArtifactSettings Settings { get; }
    public ArtifactScope Scope { get; }
    public ArtifactDelivery Delivery { get; }

    public ArtifactStore(ArtifactScope scope, ILambdaContext context) : this(scope, ArtifactSettings.Load(context),
        new AmazonS3Client(), new AmazonDynamoDBClient(), new AmazonCloudFrontClient(), new AmazonSecretsManagerClient(), Http, context, true) { }

    public ArtifactStore(ArtifactScope scope, ArtifactSettings settings, IAmazonS3 s3, IAmazonDynamoDB db,
        IAmazonCloudFront cloudFront, IAmazonSecretsManager secrets, HttpClient http, ILambdaContext? context = null, bool ownsClients = false)
    {
        settings.Validate(scope.Environment);
        Scope = scope; Settings = settings;
        this.s3 = s3; this.db = db; this.cloudFront = cloudFront; this.secrets = secrets;
        this.context = context; this.ownsClients = ownsClients;
        Delivery = new ArtifactDelivery(settings, secrets, http);
    }

    private static Dictionary<string, AttributeValue> Key(string id) => new() { ["DocumentID"] = new(id) };
    private static Dictionary<string, AttributeValue> Attributes(object value) => DynamoDocument.FromJson(JsonConvert.SerializeObject(value)).ToAttributeMap();
    private static ManagedArtifact? Artifact(Dictionary<string, AttributeValue>? values) => values?.Count > 0
        ? JsonConvert.DeserializeObject<ManagedArtifact>(DynamoDocument.FromAttributeMap(values).ToJson()) : null;

    public void Audit(string operation, string artifactId, string stage, string? failure = null)
    {
        context?.Logger.LogLine(JsonConvert.SerializeObject(new { service = "artifacts", operation, stage,
            correlation_id = context.AwsRequestId, organization_id = Scope.OrganizationId, owner_type = Scope.OwnerType,
            environment = Scope.Environment, actor_id = Scope.ActorId, artifact_id = artifactId, failure }));
    }

    public async Task<ManagedArtifact> GetAsync(string id, bool requireReady = true)
    {
        if (!Regex.IsMatch(id ?? "", "^artifact-[a-f0-9]{64}$")) throw new ArgumentException("Invalid artifact identifier.");
        var result = await db.GetItemAsync(new GetItemRequest { TableName = Table, Key = Key(id), ConsistentRead = true });
        var item = Artifact(result.Item) ?? throw new UnauthorizedAccessException("Artifact is unavailable.");
        item.RequireOwner(Scope, Settings);
        if (requireReady && item.ProcessingStatus != "Ready") throw new InvalidOperationException("Artifact is not ready for retrieval.");
        return item;
    }

    public async Task<ManagedArtifact> UploadAsync(string requestId, string part, string filename, string contentType,
        byte[] bytes, string resourceType, string resourceId, string access = "protected", string retention = "source",
        IEnumerable<string>? dependencies = null, string sourceArtifactId = "", string previousArtifactId = "")
    {
        if (bytes.LongLength is < 1 or > 16 * 1024 * 1024 || access is not ("protected" or "public") ||
            !Regex.IsMatch(resourceType, "^[a-z][a-z-]{1,40}$") ||
            !Regex.IsMatch(resourceId, "^[a-zA-Z0-9_-]{1,160}$")) throw new ArgumentException("Invalid artifact content or resource identity.");
        ValidateContent(filename, contentType, bytes);
        if (access == "public" && retention is not ("email-delivery" or "publication"))
            throw new ArgumentException("Public delivery requires an explicit publication or email-delivery classification.");
        string id = ManagedArtifact.StableId(Scope, requestId, part);
        string digest = ManagedArtifact.Hash(bytes);
        var artifact = new ManagedArtifact {
            DocumentID = id, ArtifactID = id, AccountID = Scope.MetadataPartition, OwnerType = Scope.OwnerType,
            OrganizationID = Scope.OrganizationId, Runway = Scope.Environment, VersionID = digest,
            ResourceType = resourceType, ResourceID = resourceId, OriginalFileName = filename,
            ContentType = contentType, FileSize = bytes.LongLength, ContentHash = digest, Size = bytes.Length / 1024m,
            Bucket = Settings.Bucket, Type = "managed-artifact", CreatedBy = Scope.ActorId,
            AccessClassification = access, RetentionClass = retention, Dependencies = dependencies?.Distinct().ToList() ?? new(),
            SourceArtifactID = sourceArtifactId, PreviousArtifactID = previousArtifactId
        };
        artifact.Key = $"{access}/{Scope.Partition}/{resourceType}/{resourceId}/{id}/{digest}/{ManagedArtifact.StorageFilename(filename)}";
        artifact.DeliveryPath = artifact.Key;
        artifact.Uri = S3CloudStorage.FormatObjectUri(Settings.Bucket, artifact.Key);
        // Persist only permanent public URLs. Protected references are IDs/keys, never signed URLs.
        artifact.Url = access == "public" ? Delivery.PublicUrl(artifact.Key) : "";
        artifact.RequireOwner(Scope, Settings);
        foreach (string dependency in artifact.Dependencies) await GetAsync(dependency);
        try
        {
            await db.PutItemAsync(new PutItemRequest { TableName = Table, Item = Attributes(artifact), ConditionExpression = "attribute_not_exists(DocumentID)" });
        }
        catch (ConditionalCheckFailedException)
        {
            var existing = await GetAsync(id, false);
            if (existing.ContentHash != digest || existing.ContentType != contentType || existing.Key != artifact.Key)
                throw new InvalidOperationException("The same upload request cannot be reused for different content.");
            if (existing.ProcessingStatus == "Ready")
            {
                foreach (string dependency in existing.Dependencies) await AddReferenceAsync(dependency, id);
                return existing;
            }
            if (existing.ProcessingStatus is "Removed" or "Unpublished") throw new InvalidOperationException("This artifact version has been retired.");
            artifact = existing;
        }
        string stage = "PersistingArtifacts";
        try
        {
            Audit("upload", id, stage);
            using var input = new MemoryStream(bytes, false);
            var put = new PutObjectRequest { BucketName = Settings.Bucket, Key = artifact.Key, InputStream = input,
                ContentType = contentType, ServerSideEncryptionMethod = ServerSideEncryptionMethod.AES256, IfNoneMatch = "*" };
            put.Metadata.Add("artifact-id", id);
            put.Metadata.Add("content-sha256", digest);
            put.Metadata.Add("owner-scope", Scope.MetadataPartition);
            put.Headers.ContentDisposition = part.StartsWith("original", StringComparison.Ordinal) ? "attachment" : "inline";
            put.Headers.CacheControl = access == "public" && retention == "email-delivery" ? "public,max-age=31536000,immutable" : "no-store";
            try { await s3.PutObjectAsync(put); }
            catch (AmazonS3Exception error) when (error.StatusCode == HttpStatusCode.PreconditionFailed) { /* Idempotent recovery: verify existing bytes below. */ }
            stage = "ValidatingPersistence";
            using (var stored = await s3.GetObjectAsync(Settings.Bucket, artifact.Key))
            {
                if (stored.ContentLength != bytes.LongLength || stored.Headers.ContentType != contentType ||
                    ManagedArtifact.Hash(await ArtifactDelivery.ReadBoundedAsync(stored.ResponseStream, bytes.LongLength)) != digest)
                    throw new InvalidDataException("Stored artifact verification failed.");
            }
            stage = "ValidatingDelivery";
            Audit("upload", id, stage);
            await Delivery.VerifyAsync(artifact, Scope);
            artifact.DeliveryVerifiedAt = DateTime.UtcNow;
            artifact.ProcessingStatus = "Ready";
            artifact.PublicationStatus = access == "public" ? "published" : "draft";
            artifact.LastUpdate = DateTime.UtcNow;
            artifact.FailureStage = "";
            foreach (string dependency in artifact.Dependencies) await AddReferenceAsync(dependency, id);
            await CompleteMetadataAsync(artifact);
            Audit("upload", id, "Ready");
            return artifact;
        }
        catch (Exception error)
        {
            await MarkFailedAsync(id, stage);
            Audit("upload", id, stage, error.GetType().Name);
            throw new InvalidOperationException($"Artifact import failed during {stage}. Your upload can be retried.", error);
        }
    }

    private async Task CompleteMetadataAsync(ManagedArtifact item)
    {
        string usageId = Scope.MetadataPartition + ":usage";
        try
        {
            await db.TransactWriteItemsAsync(new TransactWriteItemsRequest { TransactItems = new() {
                new TransactWriteItem { Put = new Put { TableName = Table, Item = Attributes(item),
                    ConditionExpression = "AccountID = :owner AND ProcessingStatus <> :ready", ExpressionAttributeValues = new() { [":owner"] = new(Scope.MetadataPartition), [":ready"] = new("Ready") } } },
                new TransactWriteItem { Update = new Update { TableName = Table, Key = Key(usageId),
                    UpdateExpression = "SET AccountID = :owner, #type = :type, Runway = :env ADD StoredBytes :bytes, ArtifactCount :one, " + (item.AccessClassification == "public" ? "PublicBytes" : "ProtectedBytes") + " :bytes",
                    ExpressionAttributeNames = new() { ["#type"] = "Type" },
                    ExpressionAttributeValues = new() { [":owner"] = new(Scope.MetadataPartition), [":type"] = new("artifact-usage"), [":env"] = new(Scope.Environment), [":bytes"] = new() { N = item.FileSize.ToString() }, [":one"] = new() { N = "1" } } } }
            } });
        }
        catch (TransactionCanceledException)
        {
            var current = await GetAsync(item.DocumentID, false);
            if (current.ProcessingStatus != "Ready" || current.ContentHash != item.ContentHash) throw;
        }
    }

    private async Task MarkFailedAsync(string id, string stage)
    {
        try
        {
            await db.UpdateItemAsync(new UpdateItemRequest { TableName = Table, Key = Key(id),
                UpdateExpression = "SET ProcessingStatus = :failed, FailureStage = :stage",
                ConditionExpression = "AccountID = :owner AND ProcessingStatus <> :ready",
                ExpressionAttributeValues = new() { [":owner"] = new(Scope.MetadataPartition), [":ready"] = new("Ready"), [":failed"] = new("Failed"), [":stage"] = new(stage) } });
        }
        catch (ConditionalCheckFailedException) { /* A concurrent successful retry must not be downgraded. */ }
    }

    public async Task<string> ResolveUrlAsync(string id)
    {
        var artifact = await GetAsync(id);
        Audit("access", id, artifact.AccessClassification == "protected" ? "SignedUrl" : "PublicUrl");
        return await Delivery.AuthorizedUrlAsync(artifact, Scope);
    }

    public async Task<byte[]> ReadAsync(string id)
    {
        var artifact = await GetAsync(id);
        using var result = await s3.GetObjectAsync(Settings.Bucket, artifact.Key);
        byte[] bytes = await ArtifactDelivery.ReadBoundedAsync(result.ResponseStream, artifact.FileSize);
        if (ManagedArtifact.Hash(bytes) != artifact.ContentHash) throw new InvalidDataException("Artifact checksum failed.");
        Audit("read", id, "InternalRead");
        return bytes;
    }

    public async Task AddReferenceAsync(string id, string reference)
    {
        await GetAsync(id);
        if (string.IsNullOrWhiteSpace(reference) || reference.Length > 200) throw new ArgumentException("A reference identity is required.");
        try
        {
            await db.UpdateItemAsync(new UpdateItemRequest { TableName = Table, Key = Key(id),
                UpdateExpression = "SET ReferencedBy = list_append(ReferencedBy, :refs)",
                ConditionExpression = "AccountID = :owner AND ProcessingStatus = :ready AND NOT contains(ReferencedBy, :reference)",
                ExpressionAttributeValues = new() { [":owner"] = new(Scope.MetadataPartition), [":ready"] = new("Ready"),
                    [":reference"] = new(reference), [":refs"] = new() { L = new() { new AttributeValue(reference) } } } });
        }
        catch (ConditionalCheckFailedException)
        {
            var current = await GetAsync(id);
            if (!current.ReferencedBy.Contains(reference)) throw;
        }
    }

    public async Task<(List<ManagedArtifact> Items, string Cursor)> ListAsync(string cursor = "")
    {
        Dictionary<string, AttributeValue>? start = null;
        if (cursor != "")
        {
            try { start = JsonConvert.DeserializeObject<Dictionary<string, AttributeValue>>(System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(cursor))); }
            catch { throw new ArgumentException("Invalid artifact page cursor."); }
            if (start == null || !start.TryGetValue("AccountID", out var account) || account.S != Scope.MetadataPartition)
                throw new UnauthorizedAccessException("Artifact cursor belongs to another scope.");
        }
        var result = await db.QueryAsync(new QueryRequest { TableName = Table, IndexName = "AccountID-index",
            KeyConditionExpression = "AccountID = :owner", FilterExpression = "#type = :type", Limit = 50,
            ExpressionAttributeNames = new() { ["#type"] = "Type" }, ExpressionAttributeValues = new() { [":owner"] = new(Scope.MetadataPartition), [":type"] = new("managed-artifact") }, ExclusiveStartKey = start });
        var items = result.Items.Select(Artifact).Where(item => item != null).Cast<ManagedArtifact>().ToList();
        foreach (var item in items) item.RequireOwner(Scope, Settings);
        string next = result.LastEvaluatedKey?.Count > 0 ? Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(result.LastEvaluatedKey))) : "";
        return (items, next);
    }

    public async Task<object> UsageAsync()
    {
        var result = await db.GetItemAsync(new GetItemRequest { TableName = Table, Key = Key(Scope.MetadataPartition + ":usage"), ConsistentRead = true });
        long Number(string field) => result.Item != null && result.Item.TryGetValue(field, out var value) && long.TryParse(value.N, out long number) ? number : 0;
        return new { owner_type = Scope.OwnerType, organization_id = Scope.OrganizationId, environment = Scope.Environment,
            stored_bytes = Number("StoredBytes"), protected_bytes = Number("ProtectedBytes"), public_bytes = Number("PublicBytes"), artifact_count = Number("ArtifactCount") };
    }

    public async Task<ManagedArtifact> PublishAsync(string id, string publicationId)
    {
        var source = await GetAsync(id);
        if (source.AccessClassification != "protected") throw new ArgumentException("Publication requires a protected source version.");
        byte[] bytes = await ReadAsync(id);
        string publishedContentType = source.ContentType;
        if (source.ContentType.StartsWith("text/html", StringComparison.Ordinal))
        {
            bytes = System.Text.Encoding.UTF8.GetBytes(HtmlArtifactSanitizer.Sanitize(DecodeText(bytes)).Html);
            publishedContentType = "text/html; charset=utf-8";
        }
        var published = await UploadAsync(publicationId, id, source.OriginalFileName, publishedContentType, bytes,
            "published-resources", source.ResourceID, "public", "publication", source.Dependencies, id);
        Audit("publish", published.DocumentID, "Ready");
        return published;
    }

    public async Task RemoveAsync(string id, bool unpublish = false)
    {
        var artifact = await GetAsync(id, false);
        if (artifact.RetentionClass == "email-delivery" || artifact.ReferencedBy.Count > 0)
            throw new InvalidOperationException("This artifact is retained because existing content or delivered emails may reference it.");
        if (artifact.AccessClassification == "public" && (!unpublish || artifact.RetentionClass != "publication"))
            throw new InvalidOperationException("Use explicit unpublishing for a public resource.");
        await db.UpdateItemAsync(new UpdateItemRequest { TableName = Table, Key = Key(id),
            UpdateExpression = "SET ProcessingStatus = :state", ConditionExpression = "AccountID = :owner AND size(ReferencedBy) = :zero",
            ExpressionAttributeValues = new() { [":state"] = new("Removing"), [":owner"] = new(Scope.MetadataPartition), [":zero"] = new() { N = "0" } } });
        await s3.DeleteObjectAsync(Settings.Bucket, artifact.Key);
        var invalidation = await cloudFront.CreateInvalidationAsync(new CreateInvalidationRequest { DistributionId = Settings.DistributionId,
            InvalidationBatch = new InvalidationBatch { CallerReference = id + "-" + Guid.NewGuid().ToString("N"), Paths = new Paths { Quantity = 1, Items = new() { "/" + artifact.Key } } } });
        // Do not claim revocation while an edge still holds a public copy.
        for (int attempt = 0; attempt < 30; attempt++)
        {
            var result = await cloudFront.GetInvalidationAsync(new GetInvalidationRequest { DistributionId = Settings.DistributionId, Id = invalidation.Invalidation.Id });
            if (result.Invalidation.Status == "Completed")
            {
                using var response = await Http.GetAsync(Delivery.PublicUrl(artifact.Key), HttpCompletionOption.ResponseHeadersRead);
                if (response.StatusCode is not (HttpStatusCode.Forbidden or HttpStatusCode.NotFound))
                    throw new InvalidOperationException("Artifact revocation could not be verified.");
                await db.UpdateItemAsync(new UpdateItemRequest { TableName = Table, Key = Key(id), UpdateExpression = "SET ProcessingStatus = :state, PublicationStatus = :publication",
                    ConditionExpression = "AccountID = :owner", ExpressionAttributeValues = new() { [":state"] = new("Removed"), [":publication"] = new("unpublished"), [":owner"] = new(Scope.MetadataPartition) } });
                Audit(unpublish ? "unpublish" : "remove", id, "Verified");
                return;
            }
            await Task.Delay(2000);
        }
        throw new InvalidOperationException("Artifact removal is pending CloudFront invalidation; retry to verify completion.");
    }

    public static void ValidateContent(string filename, string type, byte[] bytes)
    {
        ManagedArtifact.StorageFilename(filename);
        string extension = Path.GetExtension(filename).ToLowerInvariant();
        bool valid = (extension, type.Split(';')[0]) switch {
            (".html" or ".htm", "text/html") => ValidText(bytes),
            (".json", "application/json") => ValidJson(bytes),
            (".css", "text/css") => ValidText(bytes),
            (".zip", "application/zip") => bytes.AsSpan().StartsWith(new byte[] { 80, 75, 3, 4 }),
            (".png", "image/png") => bytes.AsSpan().StartsWith(new byte[] {137,80,78,71,13,10,26,10}),
            (".jpg" or ".jpeg", "image/jpeg") => bytes.AsSpan().StartsWith(new byte[] {255,216,255}),
            (".gif", "image/gif") => bytes.AsSpan().StartsWith("GIF8"u8),
            (".webp", "image/webp") => bytes.Length > 12 && bytes.AsSpan(0,4).SequenceEqual("RIFF"u8) && bytes.AsSpan(8,4).SequenceEqual("WEBP"u8),
            (".pdf", "application/pdf") => bytes.AsSpan().StartsWith("%PDF-"u8),
            _ => false
        };
        if (!valid) throw new ArgumentException("Artifact bytes do not match a supported content type.");
    }

    public static string TextCharset(byte[] bytes) => bytes.AsSpan().StartsWith(new byte[] { 0xff, 0xfe }) ? "utf-16le" :
        bytes.AsSpan().StartsWith(new byte[] { 0xfe, 0xff }) ? "utf-16be" : "utf-8";

    public static string DecodeText(byte[] bytes)
    {
        var charset = TextCharset(bytes);
        System.Text.Encoding encoding = charset == "utf-8" ? new System.Text.UTF8Encoding(false, true) :
            new System.Text.UnicodeEncoding(charset == "utf-16be", true, true);
        int offset = charset != "utf-8" ? 2 : bytes.AsSpan().StartsWith(new byte[] { 0xef, 0xbb, 0xbf }) ? 3 : 0;
        return encoding.GetString(bytes, offset, bytes.Length - offset);
    }

    private static bool ValidText(byte[] bytes)
    {
        try { return !DecodeText(bytes).Any(character => char.IsControl(character) && character is not ('\r' or '\n' or '\t')); }
        catch (System.Text.DecoderFallbackException) { return false; }
    }

    private static bool ValidJson(byte[] bytes)
    {
        try { Newtonsoft.Json.Linq.JToken.Parse(System.Text.Encoding.UTF8.GetString(bytes)); return true; }
        catch (JsonException) { return false; }
    }

    public void Dispose()
    {
        if (!ownsClients) return;
        s3.Dispose(); db.Dispose(); cloudFront.Dispose(); secrets.Dispose();
    }
}
