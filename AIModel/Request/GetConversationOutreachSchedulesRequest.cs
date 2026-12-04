using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.AI.Model
{
    public class GetConversationOutreachSchedulesRequest: LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        [JsonProperty("conversation_id")]
        public string ConversationID
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;
    }
}
