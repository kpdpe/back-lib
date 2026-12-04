using Newtonsoft.Json;
using System.Collections.Generic;

namespace ScanPay.TextMessaging.Model
{
    public class SendBulkTextMessagesRequest :
        TextMessagingAccountRequest
    {

        [JsonProperty("text_message_campaign_id")] public string TextMessageCampaignID { get; set; } = "";
        [JsonProperty("resource_id")] public string ResourceID { get; set; } = "";
        [JsonProperty("resource_type")] public string ResourceType { get; set; } = "campaign";
        [JsonProperty("destination_url")] public string DestinationUrl { get; set; } = "";

        [JsonProperty("group_ids")] public List<string>? GroupIDs { get; set; }
        [JsonProperty("group_type")] public string GroupType { get; set; } = "managed";
        [JsonProperty("body")] public string Body { get; set; } = "";
        [JsonProperty("country_code")] public string CountryCode { get; set; } = "US";
        [JsonProperty("from_phone_number")] public string FromPhoneNumber { get; set; } = "";
        [JsonProperty("scheduled_at_utc")] public System.DateTime? ScheduledAtUtc { get; set; }

        [JsonProperty("messages")]
        public List<SendTextMessageRequest> Messages { get; set; } =
            new List<SendTextMessageRequest>();
    }
}
