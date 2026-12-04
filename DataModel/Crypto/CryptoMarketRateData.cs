using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class CryptoMarketRates
    {
        [JsonProperty("currency")]
        public string CurrencyCode { get; set; } = DataModel.Model.CurrencyType.TypeToString(CurrencyType.Type.USD);

        [JsonProperty("rates")]
        public Dictionary<string, string> Rates { get; set; } = null;
    }

    public class CryptoMarketRateData
    {
        [JsonProperty("data")]
        public CryptoMarketRates MarketRates { get; set; } = null;
    }
}
