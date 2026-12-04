using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.AI.Model
{
    public class WebChatRequest : ChatRequest
    {
        [JsonProperty("chat_type")]
        public string Type { get; set; } = ChatType.TypeToString(DataModel.Model.ChatType.Type.Web);

    }
}
