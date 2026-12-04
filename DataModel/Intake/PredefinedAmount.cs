using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class PredefinedAmount
    {
        [JsonProperty("frequency")]
        public string Frequency { get; set; } = RecurringFrequency.FrequencyToString(RecurringFrequency.Frequency.Onetime);

        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
