using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace ScanPay.Queue.Model
{
    public class EnrollRewardsPayloadData
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("rewards_ids")]
        public List<string> RewardsIDs { get; set; } = new List<string>();
    }
}
