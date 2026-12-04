using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model
{
    public class PostWebhookChargebackEvent : LambdaRequest
    {
        [JsonProperty("payer_id")]
        public string PayerID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payee_id")]
        public string PayeeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction_id")]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction_type")]
        public string TransactionType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("chargeback_detail")]
        public ChargebackDetail ChargebackDetail { get; set; } = new ChargebackDetail();
    }
}
