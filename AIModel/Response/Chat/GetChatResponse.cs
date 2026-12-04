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
    public class GetChatResponse: LambdaResponse
    {
        [JsonProperty("conversation")]
        public ConversationView? Conversation { get; set; } = null;

#if false
        [JsonProperty("events")]
        public List<ConversationEvent> Events { get; set; } = new();
#endif
    }
}
