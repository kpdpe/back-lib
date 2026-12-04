using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Queue.Model
{
    public class ChatPayloadData
    {
        // this is id that is returned by the chat provider when a message is sent, and can be used to track delivery status of the message
        [JsonProperty("session_id")]
        public string SessionID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
