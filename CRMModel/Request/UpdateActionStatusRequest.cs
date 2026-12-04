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
    public class UpdateActionStatusRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_account_id")]
        public string OwnerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email_id")]
        public string EmailID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("action_id")]
        public string ActionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("action_tracking")]
        public ActionTracking Tracking { get; set; } = null;
    }
}
