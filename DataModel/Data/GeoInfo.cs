using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Newtonsoft.Json;

namespace ScanPay.DataModel.Model
{
    public class GeoInfo
    {
        [JsonProperty("latitude")]
        public double Latitude { get; set; } = 0;

        [JsonProperty("longitude")]
        public double Longitude { get; set; } = 0;

        [JsonProperty("time_zone_name")]
        public string TimeZoneName { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
