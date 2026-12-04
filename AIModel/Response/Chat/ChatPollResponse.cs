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
    public sealed class ChatPollResponse : LambdaResponse
    {
        [JsonProperty("session_id")]
        public string SessionID { get; set; } = "";

        [JsonProperty("state")]
        public string State { get; set; } = "queued"; // queued|processing|completed|failed

        [JsonProperty("conversation_id")]
        public string ConversationID { get; set; } = "";

        [JsonProperty("percent")]
        public int? Percent { get; set; } // optional

        [JsonProperty("blocks")]
        public List<ChatBlock> Blocks { get; set; } = new();

        [JsonProperty("error")]
        public string? Error { get; set; } // only if failed
    }
}
