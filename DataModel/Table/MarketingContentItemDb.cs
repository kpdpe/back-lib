using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    [Alias("MarketingContentItem")]
    public class MarketingContentItemDb
    {
        [PrimaryKey]
        public string ContentID { get; set; } = DefaultValue.EMPTY_STRING;

        public string PromotionSourceID { get; set; } = DefaultValue.EMPTY_STRING;
        public string PromotionSourceRevision { get; set; } = DefaultValue.EMPTY_STRING;

        public string Slug { get; set; } = DefaultValue.EMPTY_STRING;

        public string Type { get; set; } = MarketingContentType.Article;

        public string Visibility { get; set; } = "website";

        public string ArticleType { get; set; } = DefaultValue.EMPTY_STRING;

        public string Category { get; set; } = DefaultValue.EMPTY_STRING;

        public string Title { get; set; } = DefaultValue.EMPTY_STRING;

        public string Summary { get; set; } = DefaultValue.EMPTY_STRING;

        public string ExternalUrl { get; set; } = DefaultValue.EMPTY_STRING;

        public string Body { get; set; } = DefaultValue.EMPTY_STRING;

        public string HtmlDocumentID { get; set; } = DefaultValue.EMPTY_STRING;
        public string HtmlUrl { get; set; } = DefaultValue.EMPTY_STRING;
        public string PdfDocumentID { get; set; } = DefaultValue.EMPTY_STRING;
        public string PdfUrl { get; set; } = DefaultValue.EMPTY_STRING;

        public string VideoDocumentID { get; set; } = DefaultValue.EMPTY_STRING;
        public string VideoUrl { get; set; } = DefaultValue.EMPTY_STRING;
        public string VideoFilename { get; set; } = DefaultValue.EMPTY_STRING;
        public long VideoSizeBytes { get; set; } = 0;

        public string Author { get; set; } = "GiveAnywhere Team";

        public string HeroImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        public string FeaturedImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        public List<string> Tags { get; set; } = new List<string>();

        public List<string> RelatedContentIDs { get; set; } = new List<string>();

        public string SeoTitle { get; set; } = DefaultValue.EMPTY_STRING;

        public string MetaDescription { get; set; } = DefaultValue.EMPTY_STRING;

        public string CanonicalUrl { get; set; } = DefaultValue.EMPTY_STRING;

        public string Status { get; set; } = MarketingPublishStatus.Draft;

        public bool Featured { get; set; } = false;

        public int SortOrder { get; set; } = 0;

        public DateTime? PublishedAt { get; set; }

        public DateTime CreatedAt { get; set; } = DefaultValue.UtcNow();

        public DateTime UpdatedAt { get; set; } = DefaultValue.UtcNow();

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
