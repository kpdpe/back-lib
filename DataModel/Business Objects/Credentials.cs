using Newtonsoft.Json;
using ScanPay.Utility.Model;

namespace ScanPay.DataModel.Model
{
    public class Credentials
    {
        [JsonProperty("client_id")]
        public string ClientID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("key")]
        public string Key { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("secret")]
        public string Secret { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
