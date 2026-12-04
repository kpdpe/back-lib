using Newtonsoft.Json;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model;

/// <summary>Default-off, environment-scoped rollout of CRM email proposals.</summary>
public sealed class EmailEditorProposalSettings
{
    [JsonProperty("enabled")]
    public bool Enabled { get; set; }

    [JsonProperty("organizations")]
    public List<string> Organizations { get; set; } = new();
}
