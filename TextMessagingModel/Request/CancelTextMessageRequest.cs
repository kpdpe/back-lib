using Newtonsoft.Json;
using ScanPay.Utility.Model;

namespace ScanPay.TextMessaging.Model
{
    public class CancelTextMessageRequest :
        TextMessagingAccountRequest
    {
        [JsonProperty("message_id")]
        public string MessageID { get; set; } =
            DefaultValue.EMPTY_STRING;
    }
}
