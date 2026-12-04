using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class AIAssetManifest
    {
        [JsonProperty("assets")]
        public List<AIAsset> Assets { get; set; } = new();
    }

    public class AIAsset
    {
        [JsonProperty("asset_id")]
        public string AssetID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("asset_type")]
        public string AssetType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("provider")]
        public string Provider { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("bucket")]
        public string Bucket { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("key")]
        public string Key { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("url")]
        public string Url { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("prompt")]
        public string Prompt { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status")]
        public string Status { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
