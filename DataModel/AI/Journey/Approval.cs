using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class Approval
    {
        [JsonProperty("approval_id")]
        public string ApprovalID { get; set; }
            = DefaultValue.EMPTY_STRING;

        // publish_campaign
        // send_outreach
        // send_sms
        [JsonProperty("approval_type")]
        public string ApprovalType { get; set; }
            = DefaultValue.EMPTY_STRING;

        [JsonProperty("title")]
        public string Title { get; set; }
            = DefaultValue.EMPTY_STRING;

        [JsonProperty("summary")]
        public string Summary { get; set; }
            = DefaultValue.EMPTY_STRING;

        // payload for execution
        [JsonProperty("payload")]
        public Dictionary<string, object> Payload { get; set; }
            = new Dictionary<string, object>();

        [JsonProperty("requires_approval")]
        public bool RequiresApproval { get; set; } = true;
    }
}
