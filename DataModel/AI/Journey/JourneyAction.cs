using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class JourneyAction
    {
        [JsonProperty("action_type")]
        public string ActionType { get; set; } = "";

        [JsonProperty("label")]
        public string Label { get; set; } = "";

        [JsonProperty("description")]
        public string Description { get; set; } = "";

        [JsonProperty("style")]
        public string Style { get; set; } = "secondary";
        // primary, secondary, danger, link

        [JsonProperty("requires_confirmation")]
        public bool RequiresConfirmation { get; set; } = false;

        [JsonProperty("url")]
        public string Url { get; set; } = "";

        [JsonProperty("payload")]
        public Dictionary<string, object?> Payload { get; set; } = new();
    }
}
