using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class OutreachTask
    {
        [JsonProperty("week")]
        public int Week { get; set; }

        [JsonProperty("activity")]
        public string Activity { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
