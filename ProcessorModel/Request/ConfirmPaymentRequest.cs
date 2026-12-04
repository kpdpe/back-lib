using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Processor.Model
{
    public class ConfirmPaymentRequest : LambdaRequest
    {
        [JsonProperty("transaction_id")]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_intent_id")]
        public string PaymentIntentID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
