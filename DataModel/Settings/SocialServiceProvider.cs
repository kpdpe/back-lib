using Newtonsoft.Json;
using ScanPay.Utility.Model;

namespace ScanPay.DataModel.Model
{
    public class SocialServiceProvider
    {
        [JsonProperty("display_name")]
        public string DisplayName { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("supported")]
        public bool Supported { get; set; }

        [JsonProperty("oauth_enabled")]
        public bool OAuthEnabled { get; set; }

        [JsonProperty("posting_enabled")]
        public bool PostingEnabled { get; set; }

        [JsonProperty("analytics_enabled")]
        public bool AnalyticsEnabled { get; set; }

        [JsonProperty("client_id")]
        public string ClientID { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("client_secret")]
        public string ClientSecret { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("redirect_uri")]
        public string RedirectUri { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("scopes")]
        public string Scopes { get; set; } =
            DefaultValue.EMPTY_STRING;
    }
}
