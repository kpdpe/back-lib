using Newtonsoft.Json;
using ScanPay.Utility.Model;

namespace ScanPay.TextMessaging.Model
{
    public class RecordTextMessageConsentRequest :
        TextMessagingAccountRequest
    {
        [JsonProperty("contact_id")]
        public string ContactID { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("country_code")] public string CountryCode { get; set; } = "US";

        [JsonProperty("phone_number")]
        public string PhoneNumber { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("source")]
        public string Source { get; set; } =
            DefaultValue.EMPTY_STRING;
    }
}
