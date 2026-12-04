using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Rewards.Model
{
    public class RewardsJournalEntry
    {
        [JsonProperty("transaction_id")]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("rewards_point_id")]
        public string RewardsPointID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("points")]
        public long Points { get; set; } = 0;

        [JsonProperty("rewards_value")]
        public decimal RewardsValue { get; set; } = 0;

        [JsonProperty("program_name")]
        public string ProgramName { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
