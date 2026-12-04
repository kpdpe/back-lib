using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Rewards.Model
{
    public class MyRewardsPoints
    {
        [JsonProperty("rewards_point_id")]
        public string RewardsPointID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("rewards_id")]
        public string RewardsID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("consumer_id")]
        public string ConsumerID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization")]
        public string Organization { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("point_value_ratio")]
        public string PointValueRatio { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("points")]
        public long Points { get; set; } = 0;

        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0;
    }
}
