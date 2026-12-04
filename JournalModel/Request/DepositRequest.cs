using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Journal.Model
{
    public class DepositRequest
    {
        [JsonProperty("from_account_id")]
        public string FromAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("to_account_id")]
        public string ToAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("to_account_name")]
        public string ToAccountName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("from_account_name")]
        public string FromAccountName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("from_wallet_id")]
        public string FromWalletID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("to_wallet_id")]
        public string ToWalletID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0;

        [JsonProperty("fee_amount")]
        public decimal FeeAmount { get; set; } = 0;

        [JsonProperty("fund")]
        public string Fund { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction_id")]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("source_id")]
        public string SourceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("source")]
        public string Source { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("reference_id")]
        public string ReferenceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("reference_source")]
        public string ReferenceSource { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("from_account_type")]
        public string FromAccountType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("to_account_type")]
        public string ToAccountType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction")]
        public string Transaction { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
