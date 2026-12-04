using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ChatSession
    {
        [JsonProperty("session_id")]
        public string SessionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("started_at")]
        public DateTime StartAtDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("completed_at")]
        public DateTime CompletedAtDate { get; set; } = DefaultValue.UtcNow();

        // status_state
        [JsonProperty("status_state")]
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Queued);

        // runway 
        [JsonProperty("runway")]
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        // json for AppChatRequest
        [JsonProperty("appchatrequest_payload")]
        public string AppChatRequestPayload { get; set; } = DefaultValue.EMPTY_STRING;

        // json for InvocationContext 
        [JsonProperty("invocation_payload")]
        public string InvocationContextPayload { get; set; } = DefaultValue.EMPTY_STRING;

        // output after the chat session is completed, can be used for storing error message or other info
        [JsonProperty("output")]
        public string Output { get; set; } = DefaultValue.EMPTY_STRING;

        // the conversation id for the chat session, which can be used to query the conversation history from the vector database
        [JsonProperty("conversation_id")]
        public string ConversationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("last_activity_message")]
        public string LastActivityMessage { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
