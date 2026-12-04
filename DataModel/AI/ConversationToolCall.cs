using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public sealed class ConversationToolCall
    {
        [JsonProperty("tool_call_id")]
        public string ToolCallId { get; set; } = Guid.NewGuid().ToString("N");

        [JsonProperty("call_id")]
        public string CallId { get; set; } = "";               // OpenAI call_id

        [JsonProperty("name")]
        public string Name { get; set; } = "";

        [JsonProperty("arguments")]
        public string ArgumentsJson { get; set; } = "{}";

        [JsonProperty("output")]
        public string OutputJson { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status")]
        public string Status { get; set; } = "started";        // started | succeeded | failed

        [JsonProperty("error")]
        public string Error { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("create_date")]
        public DateTime CreateDateUtc { get; set; } = DateTime.UtcNow;
    }
}
