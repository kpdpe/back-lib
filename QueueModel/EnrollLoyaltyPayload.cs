using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;

namespace ScanPay.Queue.Model
{
    public class EnrollLoyaltyPayloadData
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("loyalty_ids")]
        public List<string> LoyaltyIDs { get; set; } = new List<string>();
    }
}
