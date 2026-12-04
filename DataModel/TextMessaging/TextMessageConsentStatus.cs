using Newtonsoft.Json;

namespace ScanPay.DataModel.Model
{
    public static class TextMessageConsentStatus
    {
        [JsonProperty("opted_in")]
        public const string OptedIn = "opted_in";

        [JsonProperty("opted_out")]
        public const string OptedOut = "opted_out";
    }
}
