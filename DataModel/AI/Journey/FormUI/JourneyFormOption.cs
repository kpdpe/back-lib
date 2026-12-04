using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class JourneyFormOption
    {
        [JsonProperty("label")]
        public string Label { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("value")]
        public object? Value { get; set; }

        [JsonProperty("image_url")]
        public string ImageUrl { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
