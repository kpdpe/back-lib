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
    public class PayoutAccountResponse : LambdaResponse
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transfer_id")]
        public string TransferID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0M;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_id")]
        public string PaymentID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("source_type")]
        public string SourceType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("receipt_email")]
        public string ReceiptEmail { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("paid")]
        public bool Paid { get; set; } = false;

        [JsonProperty("failure_message")]
        public string FailureMessage { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("application_fee_amount")]
        public decimal? ApplicationFeeAmount { get; set; } = 0M;

        [JsonProperty("transaction_type")]
        public string TransactionType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("reference_id")]
        public string ReferenceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transfer_date")]
        public DateTime TransferDate { get; set; } = DateTime.UtcNow;
    }
}
