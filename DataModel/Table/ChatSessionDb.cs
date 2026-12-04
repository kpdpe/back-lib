using Newtonsoft.Json;
using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("ChatSession")]
    public class ChatSessionDb
    {
        [PrimaryKey]
        public string SessionID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime StartAtDate { get; set; } = DefaultValue.UtcNow();

        public DateTime CompletedAtDate { get; set; } = DefaultValue.UtcNow();

        // status_state
        public string SessionState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Queued);

        // runway 
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        // json for AppChatRequest
        public string AppChatRequestPayload { get; set; } = DefaultValue.EMPTY_STRING;

        // json for InvocationContext 
        public string InvocationContextPayload { get; set; } = DefaultValue.EMPTY_STRING;

        // output after the chat session is completed, can be used for storing error message or other info
        public string Output { get; set; } = DefaultValue.EMPTY_STRING;

        // the conversation id for the chat session, which can be used to query the conversation history from the vector database
        public string ConversationID { get; set; } = DefaultValue.EMPTY_STRING;

        // the nonprofit organization id
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        public string Type { get; set; } = ChatType.TypeToString(DataModel.Model.ChatType.Type.Web);

        // the output mode(jspn or text) for the chat session, can be used to determine how to parse the output, default is json
        public string OutputMode { get; set; } = "json";

        public string LastActivityMessage { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

    }
}
