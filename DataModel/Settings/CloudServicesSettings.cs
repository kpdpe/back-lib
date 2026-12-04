using Newtonsoft.Json;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public class CloudServicesSettings
    {
        [JsonProperty("location_service")]
        public List<NameValue> LocationServices { get; set; } = new List<NameValue>();

        [JsonProperty("aws")]
        public AWSSettings AWS { get; set; } = new AWSSettings();

        [JsonProperty("ai_services")]
        public Dictionary<string, AIServiceProvider>? AIServiceProviders { get; set; } = null;

        [JsonProperty("search_services")]
        public Dictionary<string, ServiceProvider>? SearchServiceProviders { get; set; } = null;

        [JsonProperty("social_service_providers")]
        public Dictionary<string, SocialServiceProvider>? SocialServiceProviders { get; set; } = null;

        [JsonProperty("print_on_demand")]
        public PrintOnDemandSettings? PrintOnDemand { get; set; }

#if false
        [JsonProperty("social_login")]
        public List<SocialLogin> SocialLogins { get; set; } = new List<SocialLogin>();

        [JsonProperty("messaging_service")]
        public List<MessagingCredentials> MessagingServices { get; set; } = new List<MessagingCredentials>();

        [JsonProperty("charge_card_lookups")]
        public CardLookupSettings CardLookupSettings { get; set; } = new CardLookupSettings();
#endif
    }
}
