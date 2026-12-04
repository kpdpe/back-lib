using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class TriggerThresholdSettings
    {
        // donors that gave the specified threshold and above
        [JsonProperty("extra_large_donor_threshold")]
        public long ExtraLargeDonorThreshold { get; set; } = 2500;

        // donors that gave the specified threshold and above
        [JsonProperty("large_donor_threshold")]
        public long LargeDonorThreshold { get; set; } = 1000;

        [JsonProperty("mid_donor_threshold")]
        public long MidDonorThreshold { get; set; } = 500;

        [JsonProperty("small_donor_threshold")]
        public long SmallDonorThreshold { get; set; } = 200;

        [JsonProperty("extra_small_donor_threshold")]
        public long ExtraSmallDonorThreshold { get; set; } = 50;

        [JsonProperty("micro_donor_threshold")]
        public long MicroDonorThreshold { get; set; } = 20;
    }
}
