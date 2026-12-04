using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ConversationEvent
    {
        [JsonProperty("conversation_id")]
        public string ConversationID { get; set; } = "";

        [JsonProperty("event_sort")]
        public string EventSort { get; set; } = "";

        [JsonProperty("type")]
        public string Type { get; set; } = ""; // message | tool


        [JsonProperty("create_date_utc")]
        public DateTime CreateDateUtc { get; set; }

        // -------- Message fields --------
        [JsonProperty("role")]
        public string Role { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("content")]
        public string Content { get; set; } = DefaultValue.EMPTY_STRING;

        // -------- Tool fields --------
        [JsonProperty("tool_call_id")]
        public string ToolCallId { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("call_id")]
        public string CallId { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("tool_name")]
        public string ToolName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("arguments_json")]
        public string ArgumentsJson { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("output_json")]
        public string OutputJson { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status")]
        public string Status { get; set; } = DefaultValue.EMPTY_STRING; // started | succeeded | failed

        [JsonProperty("error")]
        public string Error { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
