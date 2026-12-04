using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System.Collections.Generic;

namespace ScanPay.Store.Model
{
    public class GetOrderInfoResponse : LambdaResponse
    {
        [JsonProperty("owner")]
        public string Owner { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_id")]
        public string OwnerID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("small_logo_path")]
        public string SmallLogoPath { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("intake_rules")]
        public IntakeRules IntakeRules { get; set; } = null;

        [JsonProperty("order")]
        public StoreFrontOrder Order { get; set; } = null;

        [JsonProperty("require_shipping_address")]
        public bool RequireAhippingAddress { get; set; } = true;

        // other available services 
        [JsonProperty("available_services")]
        public List<KeyValuePair<string, bool>> AvailableServices { get; set; } = new List<KeyValuePair<string, bool>>()
        {
            new KeyValuePair<string, bool>(ServiceType.TypeToString(ServiceType.Type.Store), false),
            new KeyValuePair<string, bool>(ServiceType.TypeToString(ServiceType.Type.Event), false),
            new KeyValuePair<string, bool>(ServiceType.TypeToString(ServiceType.Type.CRM), false)
        };

    }
}
