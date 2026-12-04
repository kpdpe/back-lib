using Newtonsoft.Json;
using ScanPay.Utility.Model;

namespace ScanPay.ResourceCenter.Model
{
    public class GetMarketingContentItemsRequest : LambdaRequest
    {
        [JsonProperty("type")]
        public string Type { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("article_type")]
        public string ArticleType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("sort_by")]
        public string SortBy { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("category")]
        public string Category { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("tag")]
        public string Tag { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("featured")]
        public bool? Featured { get; set; }

        [JsonProperty("include_drafts")]
        public bool IncludeDrafts { get; set; } = false;
    }
}
