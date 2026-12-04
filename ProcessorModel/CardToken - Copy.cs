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
    }

    public class CardToken: CardDetails
    {
        [JsonProperty("card_token")]
        public string Token { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("processor")]
        public string Processor { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("card")]
        public Card ChargeCard { get; set; } = null;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Ready);

        [JsonProperty("payment_method_id")]
        public string PaymentMethodID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("client_secret")]
        public string ClientSecret { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("runway")]
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("app_name")]
        public string AppName { get; set; } = DefaultValue.EMPTY_STRING;

    }

    public class CardPaymentSource : CardDetails
    {
        [JsonProperty("payment_method_id")]
        public string PaymentMethodID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("client_secret")]
        public string ClientSecret { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
