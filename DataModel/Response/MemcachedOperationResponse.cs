using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class MemcachedOperationResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; } = false;

        [JsonProperty("key")]
        public string Key { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("value")]
        public string Value { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("item_id")]
        public string ItemID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("item_typeof")]
        public string ItemTypeOf { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
