using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Payment.Model
{
    public class GetPayerCoverAmountResponse : LambdaResponse
    {
        [JsonProperty("charge_card_fee")]
        public FeeStructure ChargeCardFee { get; set; } = null;

        [JsonProperty("ach_fee")]
        public FeeStructure AchFee { get; set; } = null;

        [JsonProperty("crypto_fee")]
        public FeeStructure CryptoFee { get; set; } = null;

        [JsonProperty("venmo_fee")]
        public FeeStructure VenmoFee { get; set; } = null;

        [JsonProperty("paypal_fee")]
        public FeeStructure PayPalFee { get; set; } = null;

        [JsonProperty("paypal_commerce_paypal_fee")]
        public FeeStructure PayPalCommercePayPalFee { get; set; } = null;

        [JsonProperty("paypal_commerce_venmo_fee")]
        public FeeStructure PayPalCommerceVenmoFee { get; set; } = null;

        [JsonProperty("transaction_type_fee")]
        public FeeStructure TransactionTypeFee { get; set; } = null;

        [JsonProperty("transaction_type")]
        public string TransactionType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("note")]
        public string Note { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
