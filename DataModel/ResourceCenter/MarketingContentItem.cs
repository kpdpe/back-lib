using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public class MarketingContentItem
    {
        [JsonProperty("content_id")]
        public string ContentID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("promotion_source_id")]
        public string PromotionSourceID { get; set; } = DefaultValue.EMPTY_STRING;
        [JsonProperty("promotion_source_revision")]
        public string PromotionSourceRevision { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("slug")]
        public string Slug { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("type")]
        public string Type { get; set; } = MarketingContentType.Article;

        [JsonProperty("visibility")]
        public string Visibility { get; set; } = "website";

        [JsonProperty("article_type")]
        public string ArticleType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("category")]
        public string Category { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("title")]
        public string Title { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("summary")]
        public string Summary { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("external_url")]
        public string ExternalUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("body")]
        public string Body { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("html_document_id")]
        public string HtmlDocumentID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("html_url")]
        public string HtmlUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("pdf_document_id")]
        public string PdfDocumentID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("pdf_url")]
        public string PdfUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("video_document_id")]
        public string VideoDocumentID { get; set; } = DefaultValue.EMPTY_STRING;
        [JsonProperty("video_url")]
        public string VideoUrl { get; set; } = DefaultValue.EMPTY_STRING;
        [JsonProperty("video_filename")]
        public string VideoFilename { get; set; } = DefaultValue.EMPTY_STRING;
        [JsonProperty("video_size_bytes")]
        public long VideoSizeBytes { get; set; } = 0;

        [JsonProperty("author")]
        public string Author { get; set; } = "GiveAnywhere Team";

        [JsonProperty("hero_image_url")]
        public string HeroImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("featured_image_url")]
        public string FeaturedImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("tags")]
        public List<string> Tags { get; set; } = new List<string>();

        [JsonProperty("related_content_ids")]
        public List<string> RelatedContentIDs { get; set; } = new List<string>();

        [JsonProperty("seo_title")]
        public string SeoTitle { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("meta_description")]
        public string MetaDescription { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("canonical_url")]
        public string CanonicalUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status")]
        public string Status { get; set; } = MarketingPublishStatus.Draft;

        [JsonProperty("featured")]
        public bool Featured { get; set; } = false;

        [JsonProperty("sort_order")]
        public int SortOrder { get; set; } = 0;

        [JsonProperty("published_at")]
        public DateTime? PublishedAt { get; set; }

        [JsonProperty("created_at")]
        public DateTime CreatedAt { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("updated_at")]
        public DateTime UpdatedAt { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("runway")]
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
