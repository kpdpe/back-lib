using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public sealed class ChatPollPayload
    {
        [JsonProperty("session_id")]
        public string SessionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("state")]
        public string State { get; set; } = "queued";

        [JsonProperty("conversation_id")]
        public string ConversationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("percent")]
        public int? Percent { get; set; }

        [JsonProperty("blocks")]
        public List<ChatBlock> Blocks { get; set; } = new();

        [JsonProperty("error")]
        public string Error { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
