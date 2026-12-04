using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class StoreParameterExtraction
    {
        [JsonProperty("store_name")]
        public string StoreName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("store_purpose")]
        public string StorePurpose { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("store_audience")]
        public List<string> StoreAudience { get; set; } = new();

        [JsonProperty("store_category")]
        public string StoreCategory { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
