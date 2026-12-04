using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    // Published with the existing campaign intake settings; fields reuse the Data API contract.
    public class CampaignIntakeConfiguration
    {
        [JsonProperty("enabled")] public bool Enabled { get; set; }
        [JsonProperty("version")] public string Version { get; set; } = "";
        [JsonProperty("published_at")] public DateTime PublishedAt { get; set; }
        [JsonProperty("fields")] public List<DataField> Fields { get; set; } = new();
    }
}
