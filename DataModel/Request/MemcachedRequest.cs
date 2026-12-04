using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class MemcachedRequest: LambdaRequest
    {
        [JsonProperty("operation")]
        public string Operation { get; set; } = CacheOpType.TypeToString(CacheOpType.Type.Get);

        [JsonProperty("key")]
        public string Key { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("value")]
        public string Value { get; set; } = DefaultValue.EMPTY_STRING;

        // if the stored item is a dictionary, ItemID is the specific item in the dictionary to operate on
        [JsonProperty("item_id")]
        public string ItemID { get; set; } = DefaultValue.EMPTY_STRING;

        // if type is provided, use it for generics 
        [JsonProperty("item_type")]
        public Type? ItemType = null;

        // if typeof is provided, convert to type to use with generics.  If Type is also provide, this property will not be used. 
        [JsonProperty("item_typeof")]
        public string ItemTypeOf = DefaultValue.EMPTY_STRING;

        [JsonProperty("time_span")]
        public TimeSpan ExpireAtTime { get; set; } = TimeSpan.MinValue;

        [JsonProperty("date_time")]
        public DateTime? ExpireAtDate { get; set; } = null;
    }
}
