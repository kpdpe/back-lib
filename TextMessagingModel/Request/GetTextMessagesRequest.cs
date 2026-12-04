using Newtonsoft.Json;
using ScanPay.Utility.Model;

namespace ScanPay.TextMessaging.Model
{
    public class GetTextMessagesRequest :
        TextMessagingAccountRequest
    {

        [JsonProperty("next_token")] public string NextToken { get; set; } = "";
        [JsonProperty("text_message_campaign_id")] public string TextMessageCampaignID { get; set; } = "";

        [JsonProperty("batch_id")] public string BatchID { get; set; } = "";

        [JsonProperty("contact_id")]
        public string ContactID { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("status")]
        public string Status { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("limit")]
        public int Limit { get; set; } =
            100;
    }
}
