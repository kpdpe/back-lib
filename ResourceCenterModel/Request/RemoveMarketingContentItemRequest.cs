using Newtonsoft.Json;
using ScanPay.Utility.Model;

namespace ScanPay.ResourceCenter.Model
{
    public class RemoveMarketingContentItemRequest : LambdaRequest
    {
        [JsonProperty("content_id")]
        public string ContentID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
