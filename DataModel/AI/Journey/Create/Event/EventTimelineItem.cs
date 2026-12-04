using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class EventTimelineItem
    {
        [JsonProperty("when")]
        public string When { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("task")]
        public string Task { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
