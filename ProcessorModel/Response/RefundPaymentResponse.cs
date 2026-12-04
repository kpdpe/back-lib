using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Processor.Model
{
    public class RefundPaymentResponse : LambdaResponse
    {
        [JsonProperty("refund_id")]
        public string RefundID { get; set; } = "";

        [JsonProperty("payment_intent_id")]
        public string PaymentIntentID { get; set; } = "";

        [JsonProperty("charge_id")]
        public string ChargeID { get; set; } = "";

        [JsonProperty("amount")]
        public decimal Amount { get; set; }

        [JsonProperty("currency")]
        public string Currency { get; set; } = "";

        [JsonProperty("failure_reason")]
        public string FailureReason { get; set; } = "";
    }
}
