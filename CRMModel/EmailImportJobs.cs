using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.SQS;
using Amazon.SQS.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ScanPay.Artifact.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ScanPay.CRM.Model;

public static class EmailImportJobs
{
    private static Dictionary<string, AttributeValue> Key(string id) => new() { ["DocumentID"] = new("import-job-" + id) };
    private static string Text(Dictionary<string, AttributeValue> row, string key) => row != null && row.TryGetValue(key, out var value) ? value.S ?? "" : "";
    private static string InputKey(string organization, string id) => $"internal/sessions/organizations/{organization}/{id}.input.json";
    private static string ResultKey(string organization, string id) => $"internal/sessions/organizations/{organization}/{id}.result.json";
    private static void ValidateId(string id)
    {
        if (!Regex.IsMatch(id ?? "", "^[a-f0-9]{32}$")) throw new ArgumentException("Invalid import job.");
    }

    public static async Task<object> StartAsync(string organization, string actor, EmailImportCommand command, ILambdaContext context)
    {
        var settings = ArtifactSettings.Load(context);
        if (string.IsNullOrEmpty(settings.ImportQueueUrl)) throw new InvalidOperationException("Import processing is not configured.");
        string id = string.IsNullOrEmpty(command.RequestId) ? Guid.NewGuid().ToString("N") : command.RequestId;
        ValidateId(id);
        var scope = new ArtifactScope("organization", organization, settings.Environment, actor);
        string input = JsonConvert.SerializeObject(command.Input);
        if (Encoding.UTF8.GetByteCount(input) > 6 * 1024 * 1024) throw new ArgumentException("The import request is too large.");
        string hash = ManagedArtifact.Hash(Encoding.UTF8.GetBytes(input));
        using var db = new AmazonDynamoDBClient();
        using var s3 = new AmazonS3Client();
        try
        {
            await db.PutItemAsync(new PutItemRequest { TableName = ArtifactStore.Table,
                Item = new() { ["DocumentID"] = new("import-job-" + id), ["AccountID"] = new(scope.MetadataPartition),
                    ["Type"] = new("artifact-import-job"), ["OrganizationID"] = new(organization), ["OwnerType"] = new("organization"),
                    ["Runway"] = new(settings.Environment), ["CreatedBy"] = new(actor), ["State"] = new("PendingUpload"),
                    ["InputHash"] = new(hash), ["ExpiresAt"] = new() { N = DateTimeOffset.UtcNow.AddDays(1).ToUnixTimeSeconds().ToString() } },
                ConditionExpression = "attribute_not_exists(DocumentID)" });
        }
        catch (ConditionalCheckFailedException)
        {
            var existing = await ReadAsync(id, organization, scope.Environment, db);
            if (Text(existing, "InputHash") != hash) throw new ArgumentException("Choose a new import request for changed content.");
            if (Text(existing, "State") is not ("PendingUpload" or "Uploaded" or "Failed"))
                return await StatusAsync(organization, id, context);
        }
        await s3.PutObjectAsync(new PutObjectRequest { BucketName = settings.Bucket, Key = InputKey(organization, id),
            ContentBody = input, ContentType = "application/json", ServerSideEncryptionMethod = ServerSideEncryptionMethod.AES256 });
        try
        {
            await db.UpdateItemAsync(new UpdateItemRequest { TableName = ArtifactStore.Table, Key = Key(id),
                UpdateExpression = "SET #state = :uploaded REMOVE LeaseUntil, FailedStage",
                ConditionExpression = "#state IN (:pending, :uploaded, :failed)",
                ExpressionAttributeNames = new() { ["#state"] = "State" },
                ExpressionAttributeValues = new() { [":uploaded"] = new("Uploaded"), [":pending"] = new("PendingUpload"), [":failed"] = new("Failed") } });
        }
        catch (ConditionalCheckFailedException) { return await StatusAsync(organization, id, context); }
        using var sqs = new AmazonSQSClient();
        await sqs.SendMessageAsync(new SendMessageRequest { QueueUrl = settings.ImportQueueUrl, MessageBody = JsonConvert.SerializeObject(new { job_id = id }) });
        return new { job_id = id, status = "Uploaded" };
    }

    private static async Task<Dictionary<string, AttributeValue>> ReadAsync(string id, string organization, string runway, IAmazonDynamoDB db)
    {
        ValidateId(id);
        var row = (await db.GetItemAsync(new GetItemRequest { TableName = ArtifactStore.Table, Key = Key(id), ConsistentRead = true })).Item;
        if (row == null || Text(row, "Type") != "artifact-import-job" || Text(row, "OrganizationID") != organization ||
            Text(row, "Runway") != runway || Text(row, "AccountID") != $"artifact:{runway}:organization:{organization}")
            throw new UnauthorizedAccessException("Import job is not available to this organization.");
        if (!row.TryGetValue("ExpiresAt", out var expiry) || !long.TryParse(expiry.N, out long expires) || expires < DateTimeOffset.UtcNow.ToUnixTimeSeconds())
            throw new ArgumentException("Import job expired. Start a new import.");
        return row;
    }

    public static async Task<object> StatusAsync(string organization, string id, ILambdaContext context)
    {
        var settings = ArtifactSettings.Load(context);
        using var db = new AmazonDynamoDBClient();
        var row = await ReadAsync(id, organization, settings.Environment, db);
        string state = Text(row, "State");
        if (state is "Ready" or "NeedsSelection")
        {
            using var s3 = new AmazonS3Client();
            using var result = await s3.GetObjectAsync(settings.Bucket, ResultKey(organization, id));
            return JObject.Parse(Encoding.UTF8.GetString(await ArtifactDelivery.ReadBoundedAsync(result.ResponseStream, 4 * 1024 * 1024)));
        }
        return new { job_id = id, status = state, failed_stage = Text(row, "FailedStage"),
            message = state == "Failed" ? "The import could not finish. Review the file and retry; your source is retained." : "" };
    }

    public static async Task CancelAsync(string organization, string id, ILambdaContext context)
    {
        using var db = new AmazonDynamoDBClient();
        await ReadAsync(id, organization, AWSBaseClass.GetAlias(context), db);
        await SetStateAsync(id, "Cancelled", db);
    }

    private static Task SetStateAsync(string id, string state, IAmazonDynamoDB db) => db.UpdateItemAsync(new UpdateItemRequest {
        TableName = ArtifactStore.Table, Key = Key(id), UpdateExpression = "SET #state = :state",
        ConditionExpression = state == "Cancelled" ? "attribute_exists(DocumentID)" : "attribute_exists(DocumentID) AND #state <> :cancelled",
        ExpressionAttributeNames = new() { ["#state"] = "State" },
        ExpressionAttributeValues = state == "Cancelled" ? new() { [":state"] = new(state) } : new() { [":state"] = new(state), [":cancelled"] = new("Cancelled") } });

    public static async Task ProcessAsync(string id, ILambdaContext context)
    {
        ValidateId(id);
        var settings = ArtifactSettings.Load(context);
        using var db = new AmazonDynamoDBClient();
        var initial = (await db.GetItemAsync(new GetItemRequest { TableName = ArtifactStore.Table, Key = Key(id), ConsistentRead = true })).Item;
        string organization = Text(initial, "OrganizationID");
        var row = await ReadAsync(id, organization, settings.Environment, db);
        if (Text(row, "State") is "Ready" or "Cancelled" or "NeedsSelection") return;
        try
        {
            await db.UpdateItemAsync(new UpdateItemRequest { TableName = ArtifactStore.Table, Key = Key(id),
                UpdateExpression = "SET LeaseUntil = :lease", ConditionExpression = "(attribute_not_exists(LeaseUntil) OR LeaseUntil < :now) AND #state <> :cancelled AND #state <> :ready AND #state <> :selection",
                ExpressionAttributeNames = new() { ["#state"] = "State" },
                ExpressionAttributeValues = new() { [":cancelled"] = new("Cancelled"), [":ready"] = new("Ready"), [":selection"] = new("NeedsSelection"), [":lease"] = new() { N = DateTimeOffset.UtcNow.AddMinutes(5).ToUnixTimeSeconds().ToString() }, [":now"] = new() { N = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString() } } });
        }
        catch (ConditionalCheckFailedException) { throw new InvalidOperationException("Import is already processing."); }
        using var s3 = new AmazonS3Client();
        string stage = "Validating";
        try
        {
            await SetStateAsync(id, stage, db);
            using var uploaded = await s3.GetObjectAsync(settings.Bucket, InputKey(organization, id));
            byte[] input = await ArtifactDelivery.ReadBoundedAsync(uploaded.ResponseStream, 6 * 1024 * 1024);
            if (ManagedArtifact.Hash(input) != Text(row, "InputHash")) throw new InvalidDataException("Import upload checksum mismatch.");
            var request = JsonConvert.DeserializeObject<EmailImportInput>(Encoding.UTF8.GetString(input));
            stage = "Processing";
            await SetStateAsync(id, stage, db);
            var bundle = await EmailImportPipeline.ProcessAsync(request);
            object result;
            if (bundle.Candidates.Count > 1 && string.IsNullOrEmpty(bundle.Html))
            {
                result = new { candidates = bundle.Candidates, job_id = id, status = "NeedsSelection" };
                stage = "NeedsSelection";
            }
            else
            {
                stage = "ValidatingDelivery";
                await SetStateAsync(id, stage, db);
                using var store = new EmailImportStore(organization, context, Text(row, "CreatedBy"));
                await store.CreateSessionAsync(bundle, id);
                // Cancellation does not erase retained sources or public email assets.
                if (Text(await ReadAsync(id, organization, settings.Environment, db), "State") == "Cancelled") return;
                result = new { job_id = id, status = "Ready", session_id = id, html = bundle.Html, template_html = bundle.Html,
                    warnings = bundle.Warnings.Distinct().ToArray(), source = bundle.Source,
                    assets = bundle.ManagedArtifacts.Where(pair => pair.Key.StartsWith("image:")).Select(pair => new { artifact_id = pair.Value, status = "verified" }),
                    expires_at = bundle.ExpiresAt, editing_modes = new[] { "legacy_html", "visual" } };
                stage = "Ready";
            }
            await s3.PutObjectAsync(new PutObjectRequest { BucketName = settings.Bucket, Key = ResultKey(organization, id),
                ContentBody = JsonConvert.SerializeObject(result), ContentType = "application/json", ServerSideEncryptionMethod = ServerSideEncryptionMethod.AES256 });
            await SetStateAsync(id, stage, db);
            context.Logger.LogLine(JsonConvert.SerializeObject(new { service = "artifact-import", job_id = id, organization_id = organization, stage }));
        }
        catch (Exception error)
        {
            try { await db.UpdateItemAsync(new UpdateItemRequest { TableName = ArtifactStore.Table, Key = Key(id),
                ConditionExpression = "#state <> :cancelled",
                UpdateExpression = "SET #state = :failed, FailedStage = :stage REMOVE LeaseUntil",
                ExpressionAttributeNames = new() { ["#state"] = "State" }, ExpressionAttributeValues = new() { [":failed"] = new("Failed"), [":stage"] = new(stage), [":cancelled"] = new("Cancelled") } }); }
            catch (ConditionalCheckFailedException) { return; }
            context.Logger.LogLine(JsonConvert.SerializeObject(new { service = "artifact-import", job_id = id, organization_id = organization, stage, failure = error.GetType().Name }));
            throw;
        }
    }
}
