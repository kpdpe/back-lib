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
    public class GetSentEmailsRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("month")]
        public string Month { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("event_type")]
        public string EventType { get; set; } = "";

        [JsonProperty("issue_page")]
        public int IssuePage { get; set; }

        [JsonProperty("cursor")]
        public string Cursor { get; set; } = "";

        [JsonProperty("email_type")]
        public string EmailType { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
