using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Scanpay.OrganizationModel
{
    public class RewardsProgram
    {
        [JsonProperty("rewards_id")]
        public string RewardsID { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("point_value_ratio")]
        public string PointValueRatio { get; set; }
    }
}
