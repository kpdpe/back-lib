using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;

namespace ScanPay.ResourceCenter.Model
{
    public class SaveMarketingContentItemRequest : LambdaRequest
    {
        [JsonProperty("content")]
        public MarketingContentItem Content { get; set; } = new MarketingContentItem();
    }
}
