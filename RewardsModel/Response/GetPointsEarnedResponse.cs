using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Rewards.Model
{
    public class GetPointsEarnedResponse: LambdaResponse
    {
        [JsonProperty("earned_points")]
        public long EarnedPoint { get; set; } = 0;
    }
}
