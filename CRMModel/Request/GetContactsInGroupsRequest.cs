using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.CRM.Model
{
    public class GetContactsInGroupsRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("summary_only")]
        public bool SummaryOnly { get; set; }

        [JsonProperty("channel")]
        public string Channel { get; set; } = "email";

        [JsonProperty("group_type")]
        public string GroupType { get; set; } = "managed";

        [JsonProperty("group_ids")]
        public List<string> GroupIDs { get; set; } = new List<string>();
    }
}
