using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;

namespace ScanPay.Account.Model
{
    public class UserLocation: LocationInfo
    {
        [JsonProperty("account_id")]
        public string ID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("gender")]
        public string Gender { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
