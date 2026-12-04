using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Organization.Model
{
    public class HoursOfOperation
    {
        [JsonProperty("open")]
        public DateTime Open { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("close")]
        public DateTime Close { get; set; } = DefaultValue.UtcNow();
    }
}
