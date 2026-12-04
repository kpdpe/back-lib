using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

using ScanPay.Utility.Model;

namespace ScanPay.Organization.Model
{
    public class GetMyRewardsRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
