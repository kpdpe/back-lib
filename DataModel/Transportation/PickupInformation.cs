using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class PickupInformation
    {
        [JsonProperty("location")]
        public string Location { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("longitude")]
        public double Longitude { get; set; } = 0;

        [JsonProperty("latitude")]
        public double Latitude { get; set; } = 0;

        [JsonProperty("time")]
        public DateTime? Time { get; set; } = null;
    }
}
