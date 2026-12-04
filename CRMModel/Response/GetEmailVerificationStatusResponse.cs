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
    public class GetEmailVerificationStatusResponse : LambdaResponse
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // key = email / value = status
        [JsonProperty("email_statuses")]
        public List<KeyValuePair<string, string>> EmailStatuses { get; set; } = null;
    }
}
