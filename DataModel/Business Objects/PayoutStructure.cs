using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class PayoutStructure
    {
        [JsonProperty("payout_amount")]
        public decimal PayoutAmount { get; set; } = 0;

        [JsonProperty("payout_percent")]
        public decimal PayoutPercent { get; set; } = 0;

        [JsonProperty("number_payments")]
        public int NumberOfPayments { get; set; } = 0;

        [JsonProperty("payout_months")]
        public int Months { get; set; } = 0;

        [JsonProperty("payout_years")]
        public int Years { get; set; } = 0;
    }
}
