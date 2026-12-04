using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public sealed class ChatBlock
    {
        [JsonProperty("id")]
        public string Id { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("type")]
        public string Type { get; set; } = "text";

        [JsonProperty("label")]
        public string Label { get; set; } = "";

        [JsonProperty("data")]
        public JToken? Data { get; set; }

        [JsonProperty("meta")]
        public JObject? Meta { get; set; }
    }
}
