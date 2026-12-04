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
    public sealed class ContentBlock
    {
        // "text" | "tool_json" | "status" | "error"
        [JsonProperty("type")]
        public string Type { get; set; } = "text";

        // Optional label/title (e.g. tool name)
        [JsonProperty("label")]
        public string Label { get; set; } = DefaultValue.EMPTY_STRING;

        // For "text" and "status"
        [JsonProperty("text")]
        public string Text { get; set; } = DefaultValue.EMPTY_STRING;

        // For "tool_json" blocks (frontend renders tables/cards/etc.)
        [JsonProperty("data")]
        public JToken? Data { get; set; }

        // Optional metadata
        [JsonProperty("meta")]
        public JObject? Meta { get; set; }
    }
}
