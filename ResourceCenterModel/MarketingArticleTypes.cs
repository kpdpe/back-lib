using System;

namespace ScanPay.ResourceCenter.Model
{
    public static class MarketingArticleTypes
    {
        public const string Article = "article";
        public const string Blog = "blog";

        // Older article records have no subtype. Other content formats do not use it.
        public static string Normalize(string contentType, string articleType)
        {
            if (!string.Equals(contentType, Article, StringComparison.OrdinalIgnoreCase)) return "";
            return string.IsNullOrWhiteSpace(articleType) ? Article : articleType.Trim().ToLowerInvariant();
        }

        public static bool Matches(string contentType, string articleType, string filter) =>
            string.IsNullOrWhiteSpace(filter) ||
            (string.Equals(contentType, Article, StringComparison.OrdinalIgnoreCase) &&
             string.Equals(Normalize(contentType, articleType), filter.Trim(), StringComparison.OrdinalIgnoreCase));
    }
}
