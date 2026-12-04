using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

using ScanPay.Utility.Model;
using ScanPay.DataModel.Model;

namespace ScanPay.Queue.Model
{
    public class BuyGiftCardPayloadData
    {
        [JsonProperty("gift_card_id")]
        public string GiftCardID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction_id")]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("purchaser_id")]
        public string PurchaserID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("receiver_id")]
        public string ReceiverID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization")]
        public string Organization { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("price")]
        public decimal Price { get; set; } = 0;

        [JsonProperty("value")]
        public decimal Value { get; set; } = 0;

        [JsonProperty("balance")]
        public decimal Balance { get; set; } = 0;

        [JsonProperty("currency_code")]
        public string CurrencyCode { get; set; } = DataModel.Model.CurrencyType.TypeToString(CurrencyType.Type.USD);

        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
