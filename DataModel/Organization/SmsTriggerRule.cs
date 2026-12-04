using Newtonsoft.Json;

namespace ScanPay.DataModel.Model
{
    public class SmsTriggerRule
    {
        [JsonProperty("enabled")]
        public bool Enabled { get; set; }
        [JsonProperty("template_name")]
        public string TemplateName { get; set; } = "";
        [JsonProperty("body")]
        public string Body { get; set; } = "";
    }
}
