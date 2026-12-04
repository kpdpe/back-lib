using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Processor.Model
{
    public class DOB
    {
        [JsonProperty("day")]
        public long Day { get; set; } = 0;

        [JsonProperty("month")]
        public long Month { get; set; } = 0;

        [JsonProperty("year")]
        public long Year { get; set; } = 0;
    }
}
