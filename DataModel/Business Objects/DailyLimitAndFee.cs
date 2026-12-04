using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{ 
    public class DailyLimitAndFee
    {
        [JsonProperty("funding_type")]
        public string FundingType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("daily_limit")]
        public NameValue DailyLimit { get; set; } = new NameValue();

        [JsonProperty("fee")]
        public Fee Fee { get; set; } = new Fee();
    }
}
