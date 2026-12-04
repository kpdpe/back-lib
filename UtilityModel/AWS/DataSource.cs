using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model.AWS
{
    public class DataSource
    {
        [JsonProperty("region_url")]
        public string RegionUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("access_key")]
        public string AccessKey { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("access_secret")]
        public string AccessSecret { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("db_path")]
        public string DbPath { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("database")]
        public string Database { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
