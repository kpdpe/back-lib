using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;

namespace ScanPay.TextMessaging.Model
{
    public class TextMessageResponse :
        LambdaResponse
    {
        [JsonProperty("text_message")]
        public TextMessageDb? TextMessage { get; set; }
    }
}
