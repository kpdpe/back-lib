using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class ReloadableCardRules
    {
        [JsonProperty("load_limit_per_day")]
        public decimal LoadLimitPerDay { get; set; } = 0;

        [JsonProperty("load_limit_per_month")]
        public decimal LoadLimitPerMonth { get; set; } = 0;

        [JsonProperty("max_daily_balance")]
        public decimal MaxDailyBalance { get; set; } = 0;

        [JsonProperty("terms_of_use")]
        public string TermsOfUse { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
