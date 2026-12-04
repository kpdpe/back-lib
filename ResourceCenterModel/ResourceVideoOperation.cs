using Amazon.Lambda.Core;
using Amazon.S3;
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
using System.Text;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.ResourceCenter.Model
{
    public class ResourceVideoRequest
    {
        [JsonProperty("filename")] public string Filename { get; set; } = "";
        [JsonProperty("size_bytes")] public long SizeBytes { get; set; }
        [JsonProperty("document_id")] public string DocumentID { get; set; } = "";
        [JsonProperty("format")] public string Format { get; set; } = "article";
    }

    // Metadata uses the existing Document table. No AWS credentials enter browser responses.
    public static class ResourceVideoOperation
    {
        public const long MaxBytes = 1024L * 1024 * 1024;
        public const int PartBytes = 16 * 1024 * 1024;
        public static string Bucket => Environment.GetEnvironmentVariable("RESOURCE_VIDEO_BUCKET") ?? "gany-resources";
        public static string BaseUrl => (Environment.GetEnvironmentVariable("RESOURCE_VIDEO_BASE_URL") ?? "https://resources.gogiveanywhere.com").TrimEnd('/');
        public static void ValidateFile(ResourceVideoRequest request)
        {
            if (request == null || !string.Equals(Path.GetExtension(request.Filename), ".mp4", StringComparison.OrdinalIgnoreCase) || request.Filename.Length > 255)
                throw ResponseStatusFactory.BadRequest("Choose an MP4 video.");
            if (request.SizeBytes < 12 || request.SizeBytes > MaxBytes)
                throw ResponseStatusFactory.BadRequest("Video must contain 12 bytes to 1 GiB.");
        }
        public static bool IsMp4(byte[] header) => header.Length >= 12 && Encoding.ASCII.GetString(header, 4, 4) == "ftyp";
        public static string ValidateUrl(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "";
            if (value.Length > 2048 || !Uri.TryCreate(value.Trim(), UriKind.Absolute, out var uri) || uri.Scheme != "https" || uri.UserInfo.Length != 0)
                throw ResponseStatusFactory.BadRequest("Video URL must be an HTTPS URL without credentials.");
            return uri.AbsoluteUri;
        }
        private static string Prefix(ILambdaContext context) => $"webinars/{AWSBaseClass.GetAlias(context)}/";
        private static bool ValidKey(DocumentDb doc, ILambdaContext context) => doc.Key != null && (doc.Key.StartsWith(Prefix(context), StringComparison.Ordinal) || ResourceAssetOperation.IsFormatKey(doc.Key, "videos"));
        private static object Asset(DocumentDb doc) => new { document_id = doc.DocumentID, url = BaseUrl + "/" + ResourceAssetOperation.UrlPath(doc.Key), filename = Path.GetFileName(doc.Key), content_type = "video/mp4", size_bytes = (long)(doc.Size * 1024) };
        private static async Task<DocumentDb> Read(string id, string owner, ILambdaContext context)
        {
            if (!Guid.TryParse(id, out _)) throw ResponseStatusFactory.BadRequest("Invalid video upload ID.");
            var doc = await DbCRUD<DocumentDb>.ReadAsync(id, context);
            if (doc == null || doc.AccountID != owner || doc.Runway != AWSBaseClass.GetAlias(context) || doc.Bucket != Bucket || !ValidKey(doc, context) ||
                (doc.Type != "resource-video-pending" && doc.Type != "resource-video"))
                throw ResponseStatusFactory.NotFound("Video upload not found.");
            return doc;
        }
        public static async Task<object> Start(ResourceVideoRequest request, string owner, ILambdaContext context)
        {
            ValidateFile(request);
            if (string.IsNullOrWhiteSpace(owner)) throw ResponseStatusFactory.BadRequest("An authenticated editor is required.");
            var id = Guid.NewGuid().ToString();
            var doc = new DocumentDb { DocumentID = id, AccountID = owner, Runway = AWSBaseClass.GetAlias(context), Bucket = Bucket,
                Key = ResourceAssetOperation.UploadKey(request.Filename, request.Format), Type = "resource-video-pending", Size = request.SizeBytes / 1024m };
            using var s3 = new AmazonS3Client();
            try { await s3.GetObjectMetadataAsync(Bucket, doc.Key); throw ResponseStatusFactory.BadRequest("A video with this name already exists for this format. Rename the file and upload again."); }
            catch (AmazonS3Exception ex) when (ex.StatusCode == HttpStatusCode.NotFound) { }
            var start = new InitiateMultipartUploadRequest { BucketName = Bucket, Key = doc.Key, ContentType = "video/mp4" };
            start.Metadata.Add("resource-document-id", id);
            var upload = await s3.InitiateMultipartUploadAsync(start);
            doc.TypeID = upload.UploadId;
            try { await DbCRUD<DocumentDb>.CreateAsync(doc, context); }
            catch { await s3.AbortMultipartUploadAsync(new AbortMultipartUploadRequest { BucketName = Bucket, Key = doc.Key, UploadId = doc.TypeID }); throw; }
            var urls = Enumerable.Range(1, (int)Math.Ceiling(request.SizeBytes / (double)PartBytes)).Select(n =>
                s3.GetPreSignedURL(new GetPreSignedUrlRequest { BucketName = Bucket, Key = doc.Key, UploadId = doc.TypeID, PartNumber = n,
                    Verb = HttpVerb.PUT, Expires = DateTime.UtcNow.AddHours(2) })).ToArray();
            return new { document_id = id, part_size = PartBytes, part_urls = urls };
        }
        public static async Task<object> Complete(ResourceVideoRequest request, string owner, ILambdaContext context)
        {
            var doc = await Read(request?.DocumentID, owner, context);
            if (doc.Type == "resource-video") return Asset(doc); // Safe retry after a lost completion response.
            using var s3 = new AmazonS3Client();
            try
            {
                var parts = await s3.ListPartsAsync(new ListPartsRequest { BucketName = Bucket, Key = doc.Key, UploadId = doc.TypeID });
                long expected = (long)(doc.Size * 1024);
                if (parts.IsTruncated == true || parts.Parts == null || parts.Parts.Count != (int)Math.Ceiling(expected / (double)PartBytes) || parts.Parts.Sum(p => p.Size) != expected ||
                    parts.Parts.Where((p, i) => p.PartNumber != i + 1 || p.Size != Math.Min(PartBytes, expected - (long)i * PartBytes)).Any())
                    throw ResponseStatusFactory.BadRequest("Upload is incomplete or its size does not match. Retry the upload.");
                await s3.CompleteMultipartUploadAsync(new CompleteMultipartUploadRequest { BucketName = Bucket, Key = doc.Key, UploadId = doc.TypeID,
                    IfNoneMatch = "*", PartETags = parts.Parts.Select(p => new PartETag(p.PartNumber.Value, p.ETag)).ToList() });
            }
            catch (AmazonS3Exception ex) when (ex.ErrorCode == "NoSuchUpload") { /* Completion may have succeeded before a response was lost. Verify the object below. */ }
            catch (AmazonS3Exception ex) when (ex.StatusCode == HttpStatusCode.PreconditionFailed || ex.StatusCode == HttpStatusCode.Conflict)
            { throw ResponseStatusFactory.BadRequest("A video with this name already exists for this format. Rename the file and upload again."); }
            var meta = await s3.GetObjectMetadataAsync(Bucket, doc.Key);
            if (ResourceAssetOperation.IsFormatKey(doc.Key, "videos") && meta.Metadata["x-amz-meta-resource-document-id"] != doc.DocumentID)
                throw ResponseStatusFactory.BadRequest("This filename belongs to another upload. Rename the file and upload again.");
            using var data = await s3.GetObjectAsync(new GetObjectRequest { BucketName = Bucket, Key = doc.Key, ByteRange = new ByteRange(0, 11) });
            using var header = new MemoryStream(); await data.ResponseStream.CopyToAsync(header);
            if (meta.ContentLength != (long)(doc.Size * 1024) || meta.Headers.ContentType != "video/mp4" || !IsMp4(header.ToArray()))
            {
                await s3.DeleteObjectAsync(Bucket, doc.Key);
                throw ResponseStatusFactory.BadRequest("The uploaded file is not a valid MP4 or has the wrong size.");
            }
            doc.Type = "resource-video"; doc.Url = BaseUrl + "/" + ResourceAssetOperation.UrlPath(doc.Key); doc.LastUpdate = DateTime.UtcNow;
            await DbCRUD<DocumentDb>.PutAsync(doc, context);
            return Asset(doc);
        }
        public static async Task<object> Cancel(ResourceVideoRequest request, string owner, ILambdaContext context)
        {
            var doc = await Read(request?.DocumentID, owner, context);
            if (doc.Type == "resource-video-pending")
            {
                using var s3 = new AmazonS3Client();
                try { await s3.AbortMultipartUploadAsync(new AbortMultipartUploadRequest { BucketName = Bucket, Key = doc.Key, UploadId = doc.TypeID }); }
                catch (AmazonS3Exception ex) when (ex.ErrorCode == "NoSuchUpload") { }
            }
            return new { cancelled = true };
        }
        public static async Task<string> Resolve(string id, ILambdaContext context)
        {
            var doc = await DbCRUD<DocumentDb>.ReadAsync(id, context);
            if (doc == null || doc.Type != "resource-video" || doc.Runway != AWSBaseClass.GetAlias(context) || doc.Bucket != Bucket || !ValidKey(doc, context))
                throw ResponseStatusFactory.BadRequest("Complete the video upload in this environment before saving.");
            return BaseUrl + "/" + ResourceAssetOperation.UrlPath(doc.Key);
        }
    }
}
