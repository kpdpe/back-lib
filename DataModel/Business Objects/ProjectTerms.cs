using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model.Business_Objects
{
    public class ProjectTerms
    {
        [JsonProperty("payout_percent")]
        public int Percent { get; set; } = 0;

        [JsonProperty("payout_fixed_amount")]
        public decimal Amount { get; set; } = 0;

        [JsonProperty("payout_months")]
        public int Months { get; set; } = 0;

        [JsonProperty("payout_years")]
        public int Years { get; set; } = 0;
    }
}
