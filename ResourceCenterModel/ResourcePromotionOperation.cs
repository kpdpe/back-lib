using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.S3;
using ScanPay.Artifact.Model;
using Amazon.S3.Model;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.ResourceCenter.Model
{
    // A promotion is an immutable snapshot, keyed by source revision. It never updates
    // an existing production record (including one since edited or published).
    public sealed class ResourcePromotionOperation
    {
        private readonly IAmazonDynamoDB db;
        private readonly IAmazonS3 s3;
        private readonly string bucket;
        private readonly ArtifactSettings artifactSettings;
        private readonly Dictionary<string, string> copied = new();
        private readonly List<Dictionary<string, AttributeValue>> documents = new();
        private int bytesCopied;
        private string targetID = "";
        private readonly string attemptID = Guid.NewGuid().ToString();
        public ResourcePromotionOperation(IAmazonDynamoDB db, IAmazonS3 s3, string bucket, ArtifactSettings artifactSettings = null)
        { this.db = db; this.s3 = s3; this.bucket = bucket; this.artifactSettings = artifactSettings; artifactSettings?.Validate("dev"); }

        public static void RequireDevelopment(string runway)
        {
            if (runway != "dev") throw ResponseStatusFactory.BadRequest("Resources can only be promoted from development to production.");
        }
        private static string Text(Dictionary<string, AttributeValue> item, string key) => item.TryGetValue(key, out var value) ? value.S?.Trim() ?? "" : "";
        private static AttributeValue Value(string value) => new AttributeValue(value);
        private async Task<Dictionary<string, AttributeValue>> Read(string table, string key, string id) =>
            (await db.GetItemAsync(new GetItemRequest { TableName = table, ConsistentRead = true,
                Key = new() { [key] = Value(id) } })).Item;

        public static string Revision(Dictionary<string, AttributeValue> source)
        {
            // Dynamo map iteration order is not stable. Document JSON with recursively
            // sorted object properties gives the same identity on retries.
            var json = Amazon.DynamoDBv2.DocumentModel.Document.FromAttributeMap(source).ToJson();
            Newtonsoft.Json.Linq.JToken Sort(Newtonsoft.Json.Linq.JToken token) => token switch
            {
                Newtonsoft.Json.Linq.JObject obj => new Newtonsoft.Json.Linq.JObject(obj.Properties().OrderBy(p => p.Name, StringComparer.Ordinal).Select(p => new Newtonsoft.Json.Linq.JProperty(p.Name, Sort(p.Value)))),
                Newtonsoft.Json.Linq.JArray arr => new Newtonsoft.Json.Linq.JArray(arr.Select(Sort)),
                _ => token.DeepClone()
            };
            return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Sort(Newtonsoft.Json.Linq.JToken.Parse(json)).ToString(Formatting.None)))).ToLowerInvariant();
        }

        public async Task<object> PromoteAsync(string sourceID, string runway)
        {
            RequireDevelopment(runway);
            if (string.IsNullOrWhiteSpace(sourceID)) throw ResponseStatusFactory.BadRequest("Resource ID is required.");
            var source = await Read("MarketingContentItem", "ContentID", sourceID);
            if (source == null || Text(source, "Runway") != "dev") throw ResponseStatusFactory.NotFound("Development resource not found.");
            if (Text(source, "Status") == "archived") throw ResponseStatusFactory.BadRequest("Restore the archived resource before promoting it.");
            bool externalArticle = Text(source, "Type") == MarketingContentType.ExternalArticle;
            if (externalArticle) ResourceContentValidation.ValidateExternalUrl(Text(source, "ExternalUrl"));
            if (!externalArticle && string.IsNullOrWhiteSpace(Text(source, "Body")) && string.IsNullOrWhiteSpace(Text(source, "HtmlDocumentID")) && string.IsNullOrWhiteSpace(Text(source, "PdfDocumentID")) && string.IsNullOrWhiteSpace(Text(source, "VideoUrl")))
                throw ResponseStatusFactory.BadRequest("Add resource content before promoting it.");
            string revision = Revision(source);
            targetID = "promoted-" + revision;
            var existing = await Read("MarketingContentItem", "ContentID", targetID);
            if (existing?.Count > 0) return Result(existing, true);
            var target = new Dictionary<string, AttributeValue>(source);
            target["ContentID"] = Value(targetID);
            target["Runway"] = Value("prod");
            target["Status"] = Value("draft");
            target.Remove("PublishedAt");
            target["CreatedAt"] = target["UpdatedAt"] = Value(DateTime.UtcNow.ToString("o"));
            target["PromotionSourceID"] = Value(sourceID);
            target["PromotionSourceRevision"] = Value(revision);
            // A development canonical URL/related ID must not point users back into dev.
            target["CanonicalUrl"] = Value(" ");
            target["RelatedContentIDs"] = new AttributeValue { L = new List<AttributeValue>() };
            foreach (string field in new[] { "HeroImageUrl", "FeaturedImageUrl", "Body" })
                target[field] = Value(await Rewrite(Text(source, field)));
            foreach (string kind in new[] { "Html", "Pdf" })
            {
                string id = Text(source, kind + "DocumentID");
                target[kind + "Url"] = Value(" ");
                if (id.Length == 0) continue;
                var document = await Read("Document", "DocumentID", id);
                if (document == null || Text(document, "Runway") != "dev" || Text(document, "Type") != "resource-center" ||
                    Text(document, "AccountID") != AppConfigSettings.MASTER_ACCOUNT_ID || Text(document, "Bucket") != bucket)
                    throw ResponseStatusFactory.BadRequest("The source attachment does not belong to Resource Center development.");
                string key = Text(document, "Key");
                string ext = Path.GetExtension(key).ToLowerInvariant();
                if (kind == "Html" ? ext != ".html" && ext != ".htm" : ext != ".pdf")
                    throw ResponseStatusFactory.BadRequest("The attachment type does not match the resource.");
                string url = await Copy(key);
                target[kind + "Url"] = Value(url);
                target[kind + "DocumentID"] = Value(Text(documents.Single(d => Text(d, "Url") == url), "DocumentID"));
            }
            string videoID = Text(source, "VideoDocumentID");
            if (videoID.Length > 0)
            {
                var video = await Read("Document", "DocumentID", videoID);
                string sourceKey = video == null ? "" : Text(video, "Key");
                if (video == null || Text(video, "Runway") != "dev" || Text(video, "Type") != "resource-video" ||
                    Text(video, "Bucket") != ResourceVideoOperation.Bucket || !(sourceKey.StartsWith("webinars/dev/", StringComparison.Ordinal) || ResourceAssetOperation.IsFormatKey(sourceKey, "videos")) || sourceKey.Split('/').Any(p => p == "." || p == ".."))
                    throw ResponseStatusFactory.BadRequest("The source video does not belong to Resource Center development.");
                var metadata = await s3.GetObjectMetadataAsync(ResourceVideoOperation.Bucket, sourceKey);
                if (metadata.ContentLength < 12 || metadata.ContentLength > ResourceVideoOperation.MaxBytes || metadata.Headers.ContentType != "video/mp4")
                    throw ResponseStatusFactory.BadRequest("The source video has an invalid size or type.");
                string newID = Guid.NewGuid().ToString(), key = $"webinars/prod/{targetID}/{attemptID}/{newID}/video.mp4";
                // Copy inside S3; never buffer a webinar in Lambda memory.
                await s3.CopyObjectAsync(new CopyObjectRequest { SourceBucket = ResourceVideoOperation.Bucket, SourceKey = sourceKey,
                    DestinationBucket = ResourceVideoOperation.Bucket, DestinationKey = key, ETagToMatch = metadata.ETag });
                var promotedVideo = new Dictionary<string, AttributeValue>(video) {
                    ["DocumentID"] = Value(newID), ["Key"] = Value(key), ["Url"] = Value(ResourceVideoOperation.BaseUrl + "/" + key),
                    ["Runway"] = Value("prod"), ["TypeID"] = Value(" "),
                    ["CreateDate"] = Value(DateTime.UtcNow.ToString("o")), ["LastUpdate"] = Value(DateTime.UtcNow.ToString("o"))
                };
                documents.Add(promotedVideo);
                target["VideoDocumentID"] = Value(newID); target["VideoUrl"] = promotedVideo["Url"];
            }
            // References only become visible after every copy and document write succeeds.
            foreach (var document in documents)
                await db.PutItemAsync(new PutItemRequest { TableName = "Document", Item = document, ConditionExpression = "attribute_not_exists(DocumentID)" });
            try
            {
                await db.PutItemAsync(new PutItemRequest { TableName = "MarketingContentItem", Item = target, ConditionExpression = "attribute_not_exists(ContentID)" });
            }
            catch (ConditionalCheckFailedException)
            {
                return Result(await Read("MarketingContentItem", "ContentID", targetID), true);
            }
            return Result(target, false);
        }
        private object Result(Dictionary<string, AttributeValue> item, bool reused)
        {
            if (item == null || Text(item, "Runway") != "prod" || Text(item, "ContentID") != targetID)
                throw ResponseStatusFactory.BadRequest("Production promotion identity is invalid.");
            return new { content_id = targetID, status = Text(item, "Status"), reused,
                source_content_id = Text(item, "PromotionSourceID"), source_revision = Text(item, "PromotionSourceRevision") };
        }
        private async Task<string> Rewrite(string text, string sourceUrl = null)
        {
            // Resolve relative HTML/CSS asset references against the original object URL.
            if (sourceUrl != null)
            {
                var references = Regex.Matches(text, @"(?:src|href|poster|background)\s*=\s*[""'](?<url>[^""']+)[""']|url\(\s*[""']?(?<url>[^)""'\s]+)", RegexOptions.IgnoreCase)
                    .Cast<Match>().Select(m => m.Groups["url"].Value).ToList();
                foreach (Match set in Regex.Matches(text, @"srcset\s*=\s*[""']([^""']+)[""']", RegexOptions.IgnoreCase))
                    references.AddRange(set.Groups[1].Value.Split(',').Where(entry => !string.IsNullOrWhiteSpace(entry)).Select(entry => entry.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries)[0]));
                foreach (string reference in references.Distinct())
                {
                    // Group-email processing resolves standalone merge tokens per recipient.
                    // They are not relative S3 assets and must survive promotion verbatim.
                    if (Regex.IsMatch(WebUtility.HtmlDecode(reference).Trim(), @"^\[[A-Z][A-Z0-9_]*\]$")) continue;
                    if (reference.StartsWith("#") || !Uri.TryCreate(new Uri(sourceUrl), WebUtility.HtmlDecode(reference), out var resolved)) continue;
                    string key = Uri.UnescapeDataString(resolved.AbsolutePath.TrimStart('/'));
                    if (resolved.Host == bucket + ".s3.amazonaws.com" && ResourceAssetOperation.IsAssetKey(key, "dev"))
                        text = text.Replace(reference, await Copy(key) + resolved.Query + resolved.Fragment, StringComparison.Ordinal);
                }
            }
            // Only copy objects from the configured content bucket. Never fetch arbitrary URLs.
            foreach (Match match in Regex.Matches(text, @"https?://[^\s""'<>\\)]+", RegexOptions.IgnoreCase).Cast<Match>().ToArray())
            {
                string decoded = WebUtility.HtmlDecode(match.Value);
                if (!Uri.TryCreate(decoded, UriKind.Absolute, out var uri)) continue;
                string key = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/'));
                if (artifactSettings != null && uri.Host == new Uri(artifactSettings.BaseUrl).Host)
                {
                    if (uri.Scheme != "https" || uri.Query != "" || !IsManagedImageKey(key))
                        throw ResponseStatusFactory.BadRequest("Only permanent Resource Center image URLs can be promoted.");
                    text = text.Replace(match.Value, await Copy(key, artifactSettings.Bucket) + uri.Fragment, StringComparison.Ordinal);
                    continue;
                }
                if (!ResourceAssetOperation.IsAssetKey(key, "dev")) continue;
                if (ResourceAssetOperation.IsFormatKey(key) && uri.Host != bucket + ".s3.amazonaws.com") continue;
                if (uri.Host != bucket + ".s3.amazonaws.com")
                    throw ResponseStatusFactory.BadRequest("Use Resource Center uploads for development asset links before promoting.");
                string url = await Copy(key);
                text = text.Replace(match.Value, url + uri.Query + uri.Fragment, StringComparison.Ordinal);
            }
            if (Uri.UnescapeDataString(WebUtility.HtmlDecode(text).Replace("\\/", "/")).Contains("resource-center/dev/", StringComparison.OrdinalIgnoreCase) || text.Contains("data:image/", StringComparison.OrdinalIgnoreCase))
                throw ResponseStatusFactory.BadRequest("The resource contains a development or embedded asset reference that cannot be promoted. Use hosted Resource Center uploads.");
            return text;
        }
        public static bool IsManagedImageKey(string key) => Regex.IsMatch(key ?? "", @"^public/platform/resource-center-images/[a-f0-9]{64}/artifact-[a-f0-9]{64}/[a-f0-9]{64}/[^/]+\.(png|jpe?g|gif|webp)$", RegexOptions.IgnoreCase);

        private async Task<string> Copy(string sourceKey, string managedBucket = null)
        {
            if ((managedBucket == null ? !ResourceAssetOperation.IsAssetKey(sourceKey, "dev") : managedBucket != artifactSettings?.Bucket || !IsManagedImageKey(sourceKey)) || sourceKey.Split('/').Any(p => p == ".." || p == "."))
                throw ResponseStatusFactory.BadRequest("Only development Resource Center assets can be promoted.");
            if (copied.TryGetValue(sourceKey, out var cached))
            {
                if (cached.Length == 0) throw ResponseStatusFactory.BadRequest("Recursive HTML asset references cannot be promoted.");
                return cached;
            }
            if (copied.Count >= 50) throw ResponseStatusFactory.BadRequest("A promotion can contain at most 50 assets.");
            // Mark in-progress to reject recursive HTML references.
            copied[sourceKey] = "";
            using var response = await s3.GetObjectAsync(new GetObjectRequest { BucketName = managedBucket ?? bucket, Key = sourceKey });
            if (response.ContentLength <= 0 || response.ContentLength > ResourceAssetOperation.MaxBytes)
                throw ResponseStatusFactory.BadRequest("A source asset exceeds the 3 MiB limit.");
            using var data = new MemoryStream();
            await response.ResponseStream.CopyToAsync(data);
            var file = ResourceAssetOperation.Decode(new ResourceAssetUpload { Filename = sourceKey, Base64 = Convert.ToBase64String(data.ToArray()) });
            if (managedBucket != null && ManagedArtifact.Hash(file.Bytes) != sourceKey.Split('/')[5])
                throw ResponseStatusFactory.BadRequest("Resource image checksum verification failed.");
            bytesCopied += file.Bytes.Length;
            if (bytesCopied > 20 * 1024 * 1024) throw ResponseStatusFactory.BadRequest("A promotion can contain at most 20 MiB of assets.");
            byte[] bytes = file.Bytes;
            if (file.Extension == ".html" || file.Extension == ".htm") bytes = Encoding.UTF8.GetBytes(await Rewrite(Encoding.UTF8.GetString(bytes), S3CloudStorage.FormatObjectUrl(bucket, sourceKey)));
            string id = Guid.NewGuid().ToString();
            string key = $"resource-center/prod/{targetID}/{attemptID}/{id}/asset{file.Extension}";
            using var stream = new MemoryStream(bytes);
            await s3.PutObjectAsync(new PutObjectRequest { BucketName = bucket, Key = key, InputStream = stream, ContentType = file.ContentType });
            string url = S3CloudStorage.FormatObjectUrl(bucket, key);
            documents.Add(new() {
                ["DocumentID"] = Value(id), ["AccountID"] = Value(AppConfigSettings.MASTER_ACCOUNT_ID), ["Type"] = Value("resource-center"),
                ["Bucket"] = Value(bucket), ["Key"] = Value(key), ["Url"] = Value(url), ["Uri"] = Value(S3CloudStorage.FormatObjectUri(bucket, key)),
                ["Runway"] = Value("prod"), ["Size"] = new AttributeValue { N = ((decimal)bytes.Length / 1024).ToString(System.Globalization.CultureInfo.InvariantCulture) },
                ["CreateDate"] = Value(DateTime.UtcNow.ToString("o")), ["LastUpdate"] = Value(DateTime.UtcNow.ToString("o"))
            });
            copied[sourceKey] = url;
            return url;
        }
    }
}
