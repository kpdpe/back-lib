using Newtonsoft.Json;
using ScanPay.Utility.Model;

namespace ScanPay.TextMessaging.Model
{
    public class SendTextMessageRequest :
        TextMessagingAccountRequest
    {

        [JsonProperty("text_message_campaign_id")] public string TextMessageCampaignID { get; set; } = "";
        [JsonProperty("resource_id")] public string ResourceID { get; set; } = "";
        [JsonProperty("resource_type")] public string ResourceType { get; set; } = "campaign";
        [JsonProperty("destination_url")] public string DestinationUrl { get; set; } = "";

        [JsonProperty("contact_id")]
        public string ContactID { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("to_phone_number")]
        public string ToPhoneNumber { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("country_code")]
        public string CountryCode { get; set; } = "US";

        [JsonProperty("from_phone_number")]
        public string FromPhoneNumber { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("body")]
        public string Body { get; set; } =
            DefaultValue.EMPTY_STRING;
    }
}
