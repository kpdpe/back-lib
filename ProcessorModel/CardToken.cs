using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Processor.Model
{
    public class CardDetails
    {
        [JsonProperty("last_four")]
        public string LastFourDigits { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("exp_month")]
        public int ExpirationMonth { get; set; } = 0;

        [JsonProperty("exp_year")]
        public int ExpirationYear { get; set; } = 0;

        [JsonProperty("type_of_card")]
        public string Type { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("brand_of_card")]
        public string Brand { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("card_id")]
        public string CardID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("country")]
        public string Country { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class CardPaymentSource : CardDetails
    {
        [JsonProperty("payment_method_id")]
        public string PaymentMethodID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("client_secret")]
        public string ClientSecret { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class CardToken: StripeToken
    {
        [JsonProperty("last_four")]
        public string LastFourDigits { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("exp_month")]
        public int ExpirationMonth { get; set; } = 0;

        [JsonProperty("exp_year")]
        public int ExpirationYear { get; set; } = 0;

        [JsonProperty("type_of_card")]
        public string Type { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("brand_of_card")]
        public string Brand { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("card_id")]
        public string CardID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("zip")]
        public string Zip { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
