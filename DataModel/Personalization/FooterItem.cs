using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class FooterItem
    {
        [JsonProperty("label")]
        public string Label { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("link")]
        public string Link { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("column")]
        public long Column { get; set; } = 0;

        [JsonProperty("row")]
        public long Row { get; set; } = 0;
    }
}
