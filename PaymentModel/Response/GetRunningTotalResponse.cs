using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Payment.Model
{
    public class GetRunningTotalResponse : LambdaResponse
    {
        [JsonProperty("overall")]
        public decimal Overall { get; set; } = 0;

        [JsonProperty("overall_cash")]
        public decimal OverallCash { get; set; } = 0;

        [JsonProperty("overall_credit_card")]
        public decimal OverallCreditCard { get; set; } = 0;

        [JsonProperty("overall_ach")]
        public decimal OverallACH { get; set; } = 0;

        [JsonProperty("overall_rewards")]
        public decimal OverallRewards { get; set; } = 0;

        [JsonProperty("overall_rewards_points")]
        public decimal OverallRewardsPoints { get; set; } = 0;

        [JsonProperty("overall_giftcard")]
        public decimal OverallGiftCard { get; set; } = 0;

        [JsonProperty("overall_reloadable_card")]
        public decimal OverallReloadableCard { get; set; } = 0;

        [JsonProperty("overall_debit_card")]
        public decimal OverallDebitCard { get; set; } = 0;

        [JsonProperty("overall_crypto")]
        public decimal OverallCrypto { get; set; } = 0;

        [JsonProperty("overall_discount")]
        public decimal OverallDiscount { get; set; } = 0;

        [JsonProperty("transaction_type")]
        public string TransactionType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction_amount")]
        public decimal TransactionAmount { get; set; } = 0;
    }
}