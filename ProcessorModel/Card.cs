using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;

namespace ScanPay.Processor.Model
{
    public class Card
    {
        [JsonProperty("name_on_card")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("card_number")]
        public string Number { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("expiration_month")]
        public int ExpirationMonth { get; set; } = 0;

        [JsonProperty("expiration_year")]
        public int ExpirationYear { get; set; } = 0;

        [JsonProperty("cvv")]
        public string CVV { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("type")]
        public string Type { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("brand")]
        public string Brand { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("zip")]
        public string Zip { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
