using Newtonsoft.Json;
using ScanPay.Utility.Model;

namespace ScanPay.ResourceCenter.Model
{
    public class GetMarketingTestimonialsRequest : LambdaRequest
    {
        [JsonProperty("featured")]
        public bool? Featured { get; set; }

        [JsonProperty("include_drafts")]
        public bool IncludeDrafts { get; set; } = false;
    }
}
