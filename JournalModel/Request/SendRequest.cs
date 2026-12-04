using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Journal.Model
{
    public class SendRequest
    {
        [JsonProperty("sender_id")]
        public string SenderID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("receiver_id")]
        public string ReceiverID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("sender_name")]
        public string SenderName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("receiver_name")]
        public string ReceiverName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("sender_wallet_id")]
        public string SenderWalletID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("receiver_wallet_id")]
        public string ReceiverWalletID { get; set; } = DefaultValue.EMPTY_STRING;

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

        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("reference_id")]
        public string ReferenceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("reference_source")]
        public string ReferenceSource { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("sender_account_type")]
        public string SenderAccountType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("receiver_account_type")]
        public string ReceiverAccountType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction")]
        public string Transaction { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
