using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.AI.Model
{
    public class ChatRequest : LambdaRequest
    {
        [JsonProperty("conversation_id")]
        public string ConversationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("message")]
        public string Message { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("action_type")]
        public string ActionType { get; set; } = "";

        [JsonProperty("action_payload")]
        public Dictionary<string, object> ActionPayload { get; set; } = new();

        [JsonProperty("output_mode")]
        public string OutputMode { get; set; } = "json";
    }
}
