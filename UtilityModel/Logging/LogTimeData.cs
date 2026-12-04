using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model
{
    public class LogTimeData
    {
        [JsonProperty("caption")]
        public string Caption { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("milliseconds")]
        public long Ticks { get; set; } = 0;
    }
}
