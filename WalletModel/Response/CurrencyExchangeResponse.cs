using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;

namespace ScanPay.Wallet.Model
{
    public class CurrencyExchangeResponse:LambdaResponse
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("source_currency_code")]
        public string SourceCurrencyCode { get; set; } = DataModel.Model.CurrencyType.TypeToString(CurrencyType.Type.USD);

        [JsonProperty("target_currency_code")]
        public string TargetCurrencyCode { get; set; } = DataModel.Model.CurrencyType.TypeToString(CurrencyType.Type.USD);

        [JsonProperty("source_amount")]
        public decimal SourceAmount { get; set; } = 0;

        [JsonProperty("target_amount")]
        public decimal TargetAmount { get; set; } = 0;

        [JsonProperty("exchange_rate")]
        public decimal ExchangeRate { get; set; } = 0;

        [JsonProperty("exchanged_on")]
        public DateTime ExchangedOn { get; set; } = DefaultValue.UtcNow();
    }
}
