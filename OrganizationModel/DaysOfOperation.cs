using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Organization.Model
{
    public class DaysOfOperation
    {
        [JsonProperty("day")]
        public string Day { get; set; } = "Monday";

        [JsonProperty("operation_hours")]
        public HoursOfOperation Hours { get; set; } = new HoursOfOperation();
    }
}
