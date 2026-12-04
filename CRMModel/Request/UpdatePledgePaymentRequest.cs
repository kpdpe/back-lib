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
    public class UpdatePledgePaymentRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_account_id")]
        public string OwnerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("contact_id")]
        public string DonorContactID { get; set; } = null;

        [JsonProperty("pledge_id")]
        public string PledgeID { get; set; } = null;

        [JsonProperty("payment_id")]
        public string PaymentID { get; set; } = null;

        [JsonProperty("pledge_payment")]
        public PledgePayment PledgePayment { get; set; } = null;
    }
}
