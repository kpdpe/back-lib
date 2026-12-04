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
    public sealed class GetChatSessionStatusResponse : LambdaResponse
    {
        [JsonProperty("session_id")]
        public string SessionID { get; set; } = "";

        [JsonProperty("session_state")]
        public string SessionState { get; set; } = "";

        [JsonProperty("conversation_id")]
        public string ConversationID { get; set; } = "";

        [JsonProperty("state")]
        public string State { get; set; } = "queued";

        [JsonProperty("percent")]
        public int? Percent { get; set; }

        [JsonProperty("blocks")]
        public List<ChatBlock> Blocks { get; set; } = new();

        [JsonProperty("error")]
        public string? Error { get; set; }

        [JsonProperty("last_activity_message")]
        public string LastActivityMessage { get; set; } =
            string.Empty;
    }
}
