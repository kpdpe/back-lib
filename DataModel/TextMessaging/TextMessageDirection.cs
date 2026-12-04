using Newtonsoft.Json;

namespace ScanPay.DataModel.Model
{
    public static class TextMessageDirection
    {
        [JsonProperty("outbound")]
        public const string Outbound = "outbound";
        [JsonProperty("inbound")]
        public const string Inbound = "inbound";
    }
}
