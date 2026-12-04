using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public sealed class ConversationMessage
    {
        [JsonProperty("message_id")]
        public string MessageId { get; set; } = Guid.NewGuid().ToString("N");

        [JsonProperty("role")]
        public string Role { get; set; } = "";                 // user | assistant | tool

        [JsonProperty("content")]
        public string Content { get; set; } = "";

        [JsonProperty("create_date")]
        public DateTime CreateDateUtc { get; set; } = DateTime.UtcNow;

        [JsonProperty("tool_name")]
        public string ToolName { get; set; } = DefaultValue.EMPTY_STRING;                  // optional
    }
}
