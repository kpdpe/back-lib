using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class StoreFrontItemAttributeField
    {
        // example - M for medium
        [JsonProperty("label")]
        public string Label { get; set; } = DefaultValue.EMPTY_STRING;

        // example - Medium
        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        // show the attribute field?
        [JsonProperty("available")]
        public bool Available { get; set; } = false;

        // how many on hand -- MaxValue = not tracking
        [JsonProperty("number_on_hand")]
        public long NumberOnHand { get; set; } = 0;

        [JsonProperty("notification_threshold")]
        public long NotificationThreshold { get; set; } = 0;

    }
}
