using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Processor.Model
{
    public class PayoutSettlementRequest : LambdaRequest
    {
        [JsonProperty("transaction_id")]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payee_account_id")]
        public string PayeeAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0;

        [JsonProperty("net")]
        public decimal Net { get; set; } = 0;

        [JsonProperty("fee")]
        public decimal Fee { get; set; } = 0;

        [JsonProperty("xpayout_id")]
        public string xPayoutReferenceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("xtransaction_id")]
        public string xTransactionReferenceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("settlement_reference_id")]
        public string SettlementReferenceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payout_date")]
        public DateTime PayoutDate { get; set; } = DefaultValue.UtcNow();
    }
}
