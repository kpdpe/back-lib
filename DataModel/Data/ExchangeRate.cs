using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;

namespace ScanPay.DataModel.Model
{
    public class ExchangeRate
    {
        [JsonProperty("from_currency")]
        public string FromCurrencyCode { get; set; } = DataModel.Model.CurrencyType.TypeToString(CurrencyType.Type.USD);

        [JsonProperty("to_currency")]
        public string ToCurrencyCode { get; set; } = DataModel.Model.CurrencyType.TypeToString(CurrencyType.Type.USD);

        [JsonProperty("request_time")]
        public DateTime RequestTime { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("rate")]
        public decimal Rate { get; set; } = 0;
    }
}
