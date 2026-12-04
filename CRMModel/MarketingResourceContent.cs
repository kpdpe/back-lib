using Amazon.Lambda.Core;
using Amazon.S3;
using Amazon.S3.Model;
using ScanPay.DataModel.Model;
using ScanPay.ResourceCenter.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.CRM.Model
{
    // Resolve metadata afresh: publishing, archiving and asset replacement take effect before sending.
    public static class MarketingResourceContent
    {
        public const int MaxHtmlBytes = 3 * 1024 * 1024;

        public static void ValidateResource(MarketingContentItemDb resource, string runway)
        {
            if (resource == null || resource.Runway != runway)
                throw ResponseStatusFactory.BadRequest("Resource was not found in this environment.");
            if (resource.Status != MarketingPublishStatus.Published)
                throw ResponseStatusFactory.BadRequest("Publish the Resource Center resource before linking or sending it.");
            if (string.IsNullOrWhiteSpace(resource.HtmlDocumentID))
                throw ResponseStatusFactory.BadRequest("The resource must have newsletter HTML uploaded.");
        }

        public static void ValidateDocument(DocumentDb document, string kind, string runway, string bucket)
        {
            if (document == null || document.AccountID != AppConfigSettings.MASTER_ACCOUNT_ID ||
                document.Type != "resource-center" || document.Runway != runway || document.Bucket != bucket ||
                string.IsNullOrWhiteSpace(document.Key) ||
                !ResourceAssetOperation.IsAssetKey(document.Key, runway) ||
                Array.Exists(document.Key.Split('/'), part => part == ".." || part == ".") || document.Key.Contains('\\'))
                throw ResponseStatusFactory.BadRequest("Resource asset was not found in this environment.");
            var extension = Path.GetExtension(document.Key).ToLowerInvariant();
            if (kind == "html" ? extension != ".html" && extension != ".htm" : extension != ".pdf")
                throw ResponseStatusFactory.BadRequest($"Expected a {kind.ToUpperInvariant()} resource asset.");
        }

        public static async Task<(DocumentDb Html, Dictionary<string, object> Tokens)> ResolveAsync(
            string resourceID, string emailType, ILambdaContext context)
        {
            return await ResolveAsync(resourceID, emailType, AWSBaseClass.GetAlias(context),
                S3CloudStorage.GetContentBucket(context),
                id => DbCRUD<MarketingContentItemDb>.ReadAsync(id, context),
                id => DbCRUD<DocumentDb>.ReadAsync(id, context));
        }

        public static async Task<(DocumentDb Html, Dictionary<string, object> Tokens)> ResolveAsync(
            string resourceID, string emailType, string runway, string bucket,
            Func<string, Task<MarketingContentItemDb>> readResource, Func<string, Task<DocumentDb>> readDocument)
        {
            if (!string.Equals(emailType, "marketing", StringComparison.OrdinalIgnoreCase))
                throw ResponseStatusFactory.BadRequest("Resource Center content requires email_type=marketing.");
            var resource = await readResource(resourceID);
            ValidateResource(resource, runway);
            var html = await readDocument(resource.HtmlDocumentID);
            ValidateDocument(html, "html", runway, bucket);
            var tokens = new Dictionary<string, object>
            {
                ["[RESOURCE_URL]"] = S3CloudStorage.FormatObjectUrl(html.Bucket, html.Key),
                ["[RESOURCE_PDF_URL]"] = ""
            };
            if (!string.IsNullOrWhiteSpace(resource.PdfDocumentID))
            {
                var pdf = await readDocument(resource.PdfDocumentID);
                ValidateDocument(pdf, "pdf", runway, bucket);
                tokens["[RESOURCE_PDF_URL]"] = S3CloudStorage.FormatObjectUrl(pdf.Bucket, pdf.Key);
            }
            return (html, tokens);
        }

        public static async Task<string> ReadHtmlAsync(DocumentDb document)
        {
            using var client = new AmazonS3Client();
            using var response = await client.GetObjectAsync(new GetObjectRequest { BucketName = document.Bucket, Key = document.Key });
            if (response.ContentLength > MaxHtmlBytes)
                throw ResponseStatusFactory.BadRequest("Marketing HTML must be at most 3 MiB; host embedded images separately.");
            return await ReadHtmlAsync(response.ResponseStream);
        }

        public static async Task<string> ReadHtmlAsync(Stream stream)
        {
            using var bytes = new MemoryStream();
            byte[] buffer = new byte[8192];
            int count;
            while ((count = await stream.ReadAsync(buffer, 0, buffer.Length)) > 0)
            {
                if (bytes.Length + count > MaxHtmlBytes)
                    throw ResponseStatusFactory.BadRequest("Marketing HTML must be at most 3 MiB; host embedded images separately.");
                bytes.Write(buffer, 0, count);
            }
            string html;
            try { html = new UTF8Encoding(false, true).GetString(bytes.ToArray()).TrimStart('\uFEFF'); }
            catch (DecoderFallbackException) { throw ResponseStatusFactory.BadRequest("Marketing HTML must use UTF-8 encoding."); }
            if (string.IsNullOrWhiteSpace(html)) throw ResponseStatusFactory.BadRequest("Marketing HTML is empty.");
            return html;
        }
    }
}
