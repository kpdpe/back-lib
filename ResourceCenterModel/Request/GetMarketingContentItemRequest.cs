using Newtonsoft.Json;
using ScanPay.Utility.Model;

namespace ScanPay.ResourceCenter.Model
{
    public class GetMarketingContentItemRequest : LambdaRequest
    {
        [JsonProperty("content_id")]
        public string ContentID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("slug")]
        public string Slug { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("include_drafts")]
        public bool IncludeDrafts { get; set; } = false;
    }
}
