using Newtonsoft.Json;
using System.Collections.Generic;
using ScanPay.Utility.Model;

namespace ScanPay.DataModel.Model
{
    public class Processor
    {
        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("type")]
        public string Type { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("method")]
        public string Method { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("base_url")]
        public string BaseUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("refresh_url")]
        public string RefreshUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("return_url")]
        public string ReturnUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // Additional exact HTTPS origins permitted for onboarding callbacks.
        // Existing return_url and refresh_url remain the defaults.
        [JsonProperty("onboarding_return_origins")]
        public List<string> OnboardingReturnOrigins { get; set; } = new List<string>();

        [JsonProperty("webhook_id")]
        public string WebhookID { get; set; } = DefaultValue.EMPTY_STRING;

#if false
        [JsonProperty("dev_refresh_url")]
        public string DevRefreshUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("dev_return_url")]
        public string DevReturnUrl { get; set; } = DefaultValue.EMPTY_STRING;
#endif
        [JsonProperty("credentials")]
        public ProcessorCredentials Credentials { get; set; } = new ProcessorCredentials();
    }
}
