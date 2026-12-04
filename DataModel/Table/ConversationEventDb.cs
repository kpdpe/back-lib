using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("ConversationEvent")]
    public class ConversationEventDb
    {
        // PK
        [HashKey]
        public string ConversationID { get; set; } = "";

        // SK
        [RangeKey]
        public string EventSort { get; set; } = "";

        // Common
        public string Type { get; set; } = ""; // message | tool

        public DateTime CreateDateUtc { get; set; } = DateTime.UtcNow;

        public long TtlEpochSeconds { get; set; } = 0;

        // Message fields
        public string Role { get; set; } = "";      // user | assistant | tool

        public string Content { get; set; } = "";

        // Tool fields
        public string ToolCallId { get; set; } = "";

        public string CallId { get; set; } = "";       // OpenAI call_id

        public string ToolName { get; set; } = "";

        public string ArgumentsJson { get; set; } = "";

        public string OutputJson { get; set; } = "";

        public string Status { get; set; } = "";        // started | succeeded | failed

        public string Error { get; set; } = "";

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
