using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;

namespace ScanPay.Queue.Model
{
    public class BuyReloadableCardPayloadData
    {
        [JsonProperty("reloadable_card_id")]
        public string ReloadableCardID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("reloadable_card_purchase_id")]
        public string ReloadableCardPurchaseID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction_id")]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("purchaser_account_id")]
        public string PurchaserAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization")]
        public string Organization { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("card_type")]
        public string CardType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("card_name")]
        public string CardName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0;

        [JsonProperty("settlement_id")]
        public string SettlementID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_source")]
        public string PaymentSource { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_source_id")]
        public string PaymentSourceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_type")]
        public string PaymentType { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
