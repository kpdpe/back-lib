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
    public class RecentChatsResponse : LambdaResponse
    {
        [JsonProperty("total_count")]
        public long TotatCount { get; set; } = 0;

        [JsonProperty("last_recent_conversations")]
        public long LastRecentConversations { get; set; } = 0;

        [JsonProperty("conversations")]
        public List<ConversationView> Conversations { get; set; } = new List<ConversationView>();
    }
}
