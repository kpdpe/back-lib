using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using ScanPay.DataModel.Model;

namespace ScanPay.Queue.Model
{
    public class UpdateCacheDataPayloadData
    {
        // ID = can be accountID or coinPocketID depending on the data type.
        [JsonProperty("id")]
        public string ID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("cache_data_type")]
        public string DataType { get; set; } = CacheDataType.TypeToString(CacheDataType.Type.NA);
    }
}
