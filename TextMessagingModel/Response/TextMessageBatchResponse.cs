using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;

namespace ScanPay.TextMessaging.Model
{
    public class TextMessageBatchResponse :
        LambdaResponse
    {
        [JsonProperty("batch")]
        public TextMessageBatchDb? Batch { get; set; }
    }
}
