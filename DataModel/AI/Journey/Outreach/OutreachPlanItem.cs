using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class OutreachPlanItem
    {
        [JsonProperty("week")]
        public int Week { get; set; }

        [JsonProperty("activity")]
        public string Activity { get; set; } = "";

        [JsonProperty("channel")]
        public string Channel { get; set; } = "";

        [JsonProperty("goal")]
        public string Goal { get; set; } = "";
    }
}
