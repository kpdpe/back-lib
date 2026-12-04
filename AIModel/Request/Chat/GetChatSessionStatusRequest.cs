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
    public class GetChatSessionStatusRequest : LambdaRequest
    {
        [JsonProperty("session_id")]
        public string SessionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("session_state")]
        public string SessionState { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("conversation_id")]
        public string ConversationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("output")]
        public string Output { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
