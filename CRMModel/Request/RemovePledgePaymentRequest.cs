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
    public class RemovePledgePaymentRequest : LambdaRequest
    {
        // id of the nonprofit
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("contact_id")]
        public string ContactID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("pledge_id")]
        public string PledgeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_id")]
        public string PaymentID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
