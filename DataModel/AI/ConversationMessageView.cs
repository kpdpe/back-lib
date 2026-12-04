using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ConversationMessageView
    {
        [JsonProperty("role")]
        public string Role { get; set; } = "";

        [JsonProperty("content")]
        public string Content { get; set; } = "";

        [JsonProperty("blocks")]
        public List<ChatBlock> Blocks { get; set; } = new();
    }
}
