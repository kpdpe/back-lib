using Newtonsoft.Json;
using ScanPay.Utility.Model;

namespace ScanPay.TextMessaging.Model
{
    public class TextMessageWebhookRequest :
        LambdaRequest
    {

        [JsonProperty("message_id")] public string MessageID { get; set; } = "";
        [JsonProperty("event_id")] public string EventID { get; set; } = "";
        [JsonProperty("event_at_utc")] public System.DateTime EventAtUtc { get; set; }
        [JsonProperty("cost")] public decimal? Cost { get; set; }
        [JsonProperty("currency")] public string Currency { get; set; } = "";
        [JsonProperty("segment_count")] public int? SegmentCount { get; set; }

        [JsonProperty("provider")]
        public string Provider { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("provider_message_id")]
        public string ProviderMessageID { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("status")]
        public string Status { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("error_code")]
        public string ErrorCode { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("error_message")]
        public string ErrorMessage { get; set; } =
            DefaultValue.EMPTY_STRING;
    }
}
