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
    public class DeleteChatResponse: LambdaResponse
    {
        [JsonProperty("conversation_id")]
        public string ConversationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("deleted_at")]
        public DateTime? DeletedAt { get; set; } = null;
    }
}
