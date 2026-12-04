using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Rewards.Model
{
    public class RewardsProgram
    {
        [JsonProperty("program_id")]
        public string ProgramID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("point_value_ratio")]
        public string PointValueRatio { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
