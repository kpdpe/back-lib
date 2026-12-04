using Newtonsoft.Json;
using ScanPay.Account.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Account.Model
{
    public class LocationInfo
    {
        [JsonProperty("latitude")]
        public double Latitude { get; set; } = 0.0;

        [JsonProperty("longitude")]
        public double Longitude { get; set; } = 0.0;
    }
}
