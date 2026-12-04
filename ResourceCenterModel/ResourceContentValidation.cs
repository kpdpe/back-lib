using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using System;
using System.Text;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.ResourceCenter.Model
{
    public static class ResourceContentValidation
    {
        public static string ValidateExternalUrl(string value)
        {
            string url = value?.Trim() ?? "";
            if (url.Length == 0 || url.Length > 2048 ||
                url.IndexOfAny(new[] { '\r', '\n', '\t', ' ', '\\' }) >= 0 ||
                !Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps) ||
                string.IsNullOrWhiteSpace(uri.Host) || !string.IsNullOrEmpty(uri.UserInfo))
                throw ResponseStatusFactory.BadRequest("External articles require an absolute HTTP or HTTPS URL without credentials (maximum 2048 characters).");
            return url;
        }

        public static void Validate(MarketingContentItem item)
        {
            if (item == null || string.IsNullOrWhiteSpace(item.Title))
                throw ResponseStatusFactory.BadRequest("A resource title is required.");
            item.Visibility = string.IsNullOrWhiteSpace(item.Visibility) ? "website" : item.Visibility.Trim();
            if (item.Visibility != "website" && item.Visibility != "marketing_email")
                throw ResponseStatusFactory.BadRequest("Visibility must be Website or Marketing Email.");
            if (item.Title.Length > 200 || (item.Summary?.Length ?? 0) > 2000)
                throw ResponseStatusFactory.BadRequest("Title is limited to 200 characters; summary to 2000.");
            if (item.Status != MarketingPublishStatus.Draft && item.Status != MarketingPublishStatus.Published &&
                item.Status != MarketingPublishStatus.Archived)
                throw ResponseStatusFactory.BadRequest("Invalid resource publication status.");
            if (item.Type == MarketingContentType.ExternalArticle)
                item.ExternalUrl = ValidateExternalUrl(item.ExternalUrl);
            else if (!string.IsNullOrWhiteSpace(item.ExternalUrl))
                throw ResponseStatusFactory.BadRequest("External URL is only supported for external articles.");
            ResourceVideoOperation.ValidateUrl(item.VideoUrl);
            // Leave ample room below DynamoDB's item limit for metadata and resolved asset URLs.
            if (Encoding.UTF8.GetByteCount(JsonConvert.SerializeObject(item)) > 250 * 1024)
                throw ResponseStatusFactory.BadRequest("Resource metadata is too large. Upload HTML and images as files.");
            if ((item.Body ?? "").Contains("data:image/", StringComparison.OrdinalIgnoreCase))
                throw ResponseStatusFactory.BadRequest("Upload the HTML file to extract embedded images instead of pasting it into body.");
        }

        public static void RequirePublishable(MarketingContentItem item)
        {
            Validate(item);
            if (item.Type == MarketingContentType.ExternalArticle) return;
            if (string.IsNullOrWhiteSpace(item.Body) && string.IsNullOrWhiteSpace(item.HtmlDocumentID) &&
                string.IsNullOrWhiteSpace(item.PdfDocumentID) && string.IsNullOrWhiteSpace(item.VideoUrl))
                throw ResponseStatusFactory.BadRequest("Add content, a video, an HTML newsletter, or a PDF before publishing.");
        }
    }
}
