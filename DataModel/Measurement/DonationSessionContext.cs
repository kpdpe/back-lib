using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
namespace ScanPay.DataModel.Model;
public sealed class DonationSessionContext {
 [JsonProperty("entry_source")] public string EntrySource { get; set; } = "unknown";
 [JsonProperty("attribution")] public string Attribution { get; set; } = "unknown";
 [JsonProperty("utm_source")] public string? UtmSource { get; set; }
 [JsonProperty("utm_medium")] public string? UtmMedium { get; set; }
 [JsonProperty("utm_campaign")] public string? UtmCampaign { get; set; }
 [JsonProperty("referral_code")] public string? ReferralCode { get; set; }
 [JsonProperty("device_category")] public string DeviceCategory { get; set; } = "unknown";
 [JsonProperty("viewport_category")] public string ViewportCategory { get; set; } = "small";
 [JsonProperty("browser_family")] public string BrowserFamily { get; set; } = "other";
 [JsonExtensionData] public IDictionary<string,JToken>? Extra { get; set; }
 public bool Valid() => (Extra == null || Extra.Count == 0) &&
  new[]{"qr_scan","donate_button","campaign_link","referral","unknown"}.Contains(EntrySource) &&
  Attribution == (EntrySource == "unknown" ? "unknown" : "client_marker") &&
  new[]{"mobile","tablet","desktop","unknown"}.Contains(DeviceCategory) &&
  new[]{"small","medium","large"}.Contains(ViewportCategory) &&
  new[]{"edge","chrome","firefox","safari","other"}.Contains(BrowserFamily) &&
  new[]{UtmSource,UtmMedium,UtmCampaign,ReferralCode}.All(v => v == null || Regex.IsMatch(v, "\\A[A-Za-z0-9_-]{1,64}\\z"));
}
