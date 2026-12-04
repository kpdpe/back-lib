using Newtonsoft.Json;
namespace ScanPay.DataModel.Model
{
    public sealed class SponsorshipRaffleBundle
    {
        [JsonProperty("prize_id")] public string PrizeID { get; set; } = "";
        [JsonProperty("bundle_id")] public string BundleID { get; set; } = "";
        [JsonProperty("bundle_quantity"), JsonConverter(typeof(WholeRaffleQuantityConverter))] public long BundleQuantity { get; set; }
        [JsonProperty("prize_name")] public string PrizeName { get; set; } = "";
        [JsonProperty("bundle_name")] public string BundleName { get; set; } = "";
        [JsonProperty("entries_per_bundle")] public int EntriesPerBundle { get; set; }
        [JsonProperty("included_entries")] public long IncludedEntries => checked(BundleQuantity * EntriesPerBundle);
    }
}
