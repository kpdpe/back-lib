using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;

namespace ScanPay.DataModel.Model
{
    public class DataSourceSetting
    {
        [JsonProperty("region")]
        public string Region { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("access_key")]
        public string AccessKey { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("access_secret")]
        public string AccessSecret { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DataSourceType.TypeToString(DataSourceType.Type.Athena);

        [JsonProperty("database")]
        public string Database { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("output_location")]
        public string OutputLocation { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class RelationalDataSourceSetting
    {
        [JsonProperty("name")]
        public string Name { get; set; } = DataSourceType.TypeToString(DataSourceType.Type.Postgres);

        [JsonProperty("host")]
        public string Host { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("database")]
        public string Database { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("username")]
        public string Username { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("password")]
        public string Password { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("port")]
        public long Port { get; set; } = 0;
    }
}
