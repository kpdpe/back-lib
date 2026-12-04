using Amazon.Lambda.Core;
using ScanPay.Artifact.Model;
using Amazon.S3;
using Amazon.S3.Model;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.ResourceCenter.Model
{
    public class ResourceAssetUpload
    {
        [JsonProperty("filename")] public string Filename { get; set; } = "";
        [JsonProperty("base64")] public string Base64 { get; set; } = "";
        [JsonProperty("format")] public string Format { get; set; } = "article";
    }

    public static class ResourceAssetOperation
    {
        public const int MaxBytes = 3 * 1024 * 1024;
        private static readonly string[] Formats = { "marketing", "article", "newsletter", "guide", "fundraising_tip", "product_update", "webinar", "case_study", "partner_resource", "ai_fundraising", "faq" };
        public static string UploadKey(string filename, string format)
        {
            if (string.IsNullOrWhiteSpace(filename) || filename.Length > 255 || filename != filename.Trim() || filename.Any(c => char.IsControl(c) || c == '/' || c == '\\') || filename == "." || filename == "..")
                throw ResponseStatusFactory.BadRequest("Use a filename without folders or leading/trailing spaces.");
            format = (format ?? "article").Trim().ToLowerInvariant();
            if (!Formats.Contains(format)) throw ResponseStatusFactory.BadRequest("Choose a valid resource format before uploading.");
            string prefix = Path.GetExtension(filename).ToLowerInvariant() switch {
                ".mp4" => "videos", ".html" or ".htm" => "html-files", ".pdf" => "downloads",
                ".png" or ".jpg" or ".jpeg" or ".gif" or ".webp" => "Images",
                _ => throw ResponseStatusFactory.BadRequest("Unsupported resource file type.")
            };
            return $"{prefix}/{format}/{filename}";
        }
        public static bool IsFormatKey(string key, string prefix = null)
        {
            if (string.IsNullOrEmpty(key) || key.Split('/').Length != 3) return false;
            var parts = key.Split('/');
            try { return (prefix == null || parts[0] == prefix) && UploadKey(parts[2], parts[1]) == key; }
            catch (ResponseStatusException) { return false; }
        }
        public static bool IsAssetKey(string key, string runway) => key != null &&
            (key.StartsWith($"resource-center/{runway}/", StringComparison.Ordinal) ||
             (IsFormatKey(key) && !key.StartsWith("videos/", StringComparison.Ordinal)));
        public static string UrlPath(string key) => string.Join("/", key.Split('/').Select(Uri.EscapeDataString));

        public static (byte[] Bytes, string ContentType, string Extension) Decode(ResourceAssetUpload upload)
        {
            if (upload == null || string.IsNullOrWhiteSpace(upload.Filename) || string.IsNullOrWhiteSpace(upload.Base64))
                throw ResponseStatusFactory.BadRequest("Filename and base64 file content are required.");
            if (upload.Base64.Length > 4 * ((MaxBytes + 2) / 3))
                throw ResponseStatusFactory.BadRequest("Each resource file must be at most 3 MiB.");
            byte[] bytes;
            try { bytes = Convert.FromBase64String(upload.Base64); }
            catch (FormatException) { throw ResponseStatusFactory.BadRequest("Invalid base64 file content."); }
            if (bytes.Length == 0 || bytes.Length > MaxBytes)
                throw ResponseStatusFactory.BadRequest("Each resource file must contain 1 byte to 3 MiB.");
            string ext = Path.GetExtension(upload.Filename).ToLowerInvariant();
            string mime = ext switch
            {
                ".html" or ".htm" => "text/html; charset=utf-8",
                ".pdf" => "application/pdf",
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".gif" => "image/gif",
                ".webp" => "image/webp",
                _ => throw ResponseStatusFactory.BadRequest("Use HTML, PDF, PNG, JPEG, GIF, or WebP files.")
            };
            bool valid = ext switch
            {
                ".pdf" => bytes.AsSpan().StartsWith(Encoding.ASCII.GetBytes("%PDF-")),
                ".png" => bytes.AsSpan().StartsWith(new byte[] {137,80,78,71,13,10,26,10}),
                ".jpg" or ".jpeg" => bytes.AsSpan().StartsWith(new byte[] {255,216,255}),
                ".gif" => bytes.AsSpan().StartsWith(Encoding.ASCII.GetBytes("GIF87a")) || bytes.AsSpan().StartsWith(Encoding.ASCII.GetBytes("GIF89a")),
                ".webp" => bytes.Length >= 12 && Encoding.ASCII.GetString(bytes,0,4) == "RIFF" && Encoding.ASCII.GetString(bytes,8,4) == "WEBP",
                _ => true
            };
            if (!valid) throw ResponseStatusFactory.BadRequest("File content does not match its extension.");
            if (ext == ".html" || ext == ".htm")
            {
                string html;
                try { html = new UTF8Encoding(false, true).GetString(bytes); }
                catch (DecoderFallbackException) { throw ResponseStatusFactory.BadRequest("HTML must use UTF-8 encoding."); }
                if (html.Contains("data:image/", StringComparison.OrdinalIgnoreCase))
                    throw ResponseStatusFactory.BadRequest("Upload embedded images separately before uploading the HTML.");
            }
            return (bytes, mime, ext);
        }

        public static async Task<object> UploadAsync(ResourceAssetUpload upload, ILambdaContext context, string actorId)
        {
            var file = Decode(upload);
            // Validate the same filename/format contract before choosing a storage backend.
            UploadKey(upload.Filename, upload.Format);
            if (file.ContentType.StartsWith("image/", StringComparison.Ordinal))
            {
                // OperationsAccessPolicy authorizes the editor at the route boundary.
                // Resource Center is the platform catalog, not an organization-owned upload.
                using var store = new ArtifactStore(new ArtifactScope("platform", "", AWSBaseClass.GetAlias(context), actorId), context);
                string digest = ManagedArtifact.Hash(file.Bytes);
                var image = await store.UploadAsync("resource-center-image-" + digest, upload.Filename,
                    upload.Filename, file.ContentType, file.Bytes, "resource-center-images", digest,
                    access: "public", retention: "email-delivery");
                return new { document_id = image.ArtifactID, url = image.Url, filename = upload.Filename,
                    content_type = image.ContentType, size_bytes = image.FileSize };
            }
            string id = Guid.NewGuid().ToString();
            string runway = AWSBaseClass.GetAlias(context);
            string bucket = S3CloudStorage.GetContentBucket(context);
            string key = UploadKey(upload.Filename, upload.Format);
            using (var s3 = new AmazonS3Client())
            using (var stream = new MemoryStream(file.Bytes))
            {
                try { await s3.PutObjectAsync(new PutObjectRequest
                {
                    BucketName = bucket, Key = key, InputStream = stream,
                    ContentType = file.ContentType, IfNoneMatch = "*"
                }); }
                catch (AmazonS3Exception ex) when (ex.StatusCode == HttpStatusCode.PreconditionFailed || ex.StatusCode == HttpStatusCode.Conflict)
                { throw ResponseStatusFactory.BadRequest("A file with this name already exists for this format. Rename the file and upload again."); }
            }
            string url = S3CloudStorage.FormatObjectUrl(bucket, UrlPath(key));
            await DbCRUD<DocumentDb>.CreateAsync(new DocumentDb
            {
                DocumentID = id, AccountID = AppConfigSettings.MASTER_ACCOUNT_ID, Type = "resource-center",
                Bucket = bucket, Key = key, Url = url, Uri = S3CloudStorage.FormatObjectUri(bucket, key),
                Size = file.Bytes.Length / 1024m, Runway = runway
            }, context);
            return new { document_id = id, url, filename = Path.GetFileName(upload.Filename), content_type = file.ContentType, size_bytes = file.Bytes.Length };
        }

        public static async Task<string> ResolveUrlAsync(string documentID, string kind, ILambdaContext context)
        {
            if (string.IsNullOrWhiteSpace(documentID)) return "";
            var doc = await DbCRUD<DocumentDb>.ReadAsync(documentID, context);
            string runway = AWSBaseClass.GetAlias(context);
            if (doc == null || doc.AccountID != AppConfigSettings.MASTER_ACCOUNT_ID || doc.Type != "resource-center" ||
                doc.Runway != runway || doc.Bucket != S3CloudStorage.GetContentBucket(context) ||
                !IsAssetKey(doc.Key, runway))
                throw ResponseStatusFactory.BadRequest("Resource asset was not found in this environment.");
            string ext = Path.GetExtension(doc.Key).ToLowerInvariant();
            if (kind == "html" ? ext != ".html" && ext != ".htm" : ext != ".pdf")
                throw ResponseStatusFactory.BadRequest($"Expected a {kind.ToUpperInvariant()} resource asset.");
            return S3CloudStorage.FormatObjectUrl(doc.Bucket, UrlPath(doc.Key));
        }
    }
}

