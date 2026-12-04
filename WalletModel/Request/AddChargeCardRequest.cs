using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;

namespace ScanPay.Wallet.Model
{
    public class AddChargeCardRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name_on_card")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("card_number")]
        public string Number { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("exp_month")]
        public int ExpirationMonth { get; set; } = 1;

        [JsonProperty("exp_year")]
        public int ExpirationYear { get; set; } = 2019;

        [JsonProperty("cvv")]
        public string CVV { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("zip")]
        public string Zip { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("card_image")]
        public string CardImage { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("redacted_card_number")]
        public string RedactedCardNumber { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("phone_number")]
        public string PhoneNumber { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("default_payment_source")]
        public WalletPaymentSource DefaultPaymentSource { get; set; } = null;

    }
}
