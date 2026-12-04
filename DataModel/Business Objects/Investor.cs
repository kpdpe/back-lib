using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class Investor
    {
        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0;

        [JsonProperty("currency_code")]
        public string CurrencyCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("invested_on")]
        public DateTime InvestedOn { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("investment_id")]
        public string InvestmentID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("investment_type")]
        public string InvestmentType { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
