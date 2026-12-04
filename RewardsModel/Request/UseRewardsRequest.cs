using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Rewards.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Rewards.Model
{
    public class UseRewardsRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction_id")]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("source")]
        public string Source { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("source_id")]
        public string SourceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("my_rewards")]
        public MyRewardsPoints MyRewardsPoints { get; set; } = new MyRewardsPoints();
    }
}
