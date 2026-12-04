using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Payment.Model
{
    public class AddTransactionFeeRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("processor")]
        public string Processor { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_method")]
        public string PaymentMethod { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction_type")]
        public string TransactionType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("fee_structure")]
        public FeeStructure FeeStructure { get; set; } = new FeeStructure();
    }
}
