using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Wallet.Model
{
    public class CurrencyExchangeRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("source_currency_code")]
        public string SourceCurrencyCode { get; set; } = DataModel.Model.CurrencyType.TypeToString(CurrencyType.Type.USD);

        [JsonProperty("target_currency_code")]
        public string TargetCurrencyCode { get; set; } = DataModel.Model.CurrencyType.TypeToString(CurrencyType.Type.USD);

        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0;

        [JsonProperty("exchanged_on")]
        public DateTime ExchangedOn{ get; set; } = DefaultValue.UtcNow();
    }
}
