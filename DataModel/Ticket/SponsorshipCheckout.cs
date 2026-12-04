using Newtonsoft.Json;
namespace ScanPay.DataModel.Model
{
    public class SponsorshipCheckoutRequest
    {
        [JsonProperty("sponsorship_package_id")] public string PackageID { get; set; } = "";
        [JsonProperty("event_id")] public string EventID { get; set; } = "";
        [JsonProperty("quantity")] public long Quantity { get; set; } = 1;
        [JsonProperty("payer_name")] public string PayerName { get; set; } = "";
        [JsonProperty("sponsor")] public EventSponsor Sponsor { get; set; } = new();
        [JsonProperty("additional_info")] public string AdditionalInfo { get; set; } = "";
    }
    // Saved by the server on the existing checkout order; never populated from client prices.
    public class SponsorshipCheckout
    {
        public string PackagesJson { get; set; } = "[]";
        // Server-only cart snapshot. Empty channel preserves sponsorship-only orders.
        public string CartChannel { get; set; } = "";
        public decimal CartAmount { get; set; }
        public int CartLineCount { get; set; }

        public string PackageID { get; set; } = "";
        public string EventID { get; set; } = "";
        public string PackageName { get; set; } = "";
        public string PayerName { get; set; } = "";
        public long Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string IncludedRaffleBundlesJson { get; set; } = "[]";
        public long IncludedAdmissions { get; set; }
        // PocoDynamo does not recursively persist this nested POCO. Keep the
        // sponsor as JSON at the snapshot boundary, preserving the typed API.
        [ServiceStack.DataAnnotations.Ignore]
        [System.Runtime.Serialization.IgnoreDataMember]
        [JsonIgnore]
        public EventSponsor Sponsor { get; set; } = new();
        public string SponsorJson
        {
            get => JsonConvert.SerializeObject(Sponsor);
            set => Sponsor = string.IsNullOrWhiteSpace(value)
                ? new EventSponsor() : JsonConvert.DeserializeObject<EventSponsor>(value) ?? new EventSponsor();
        }
        public string AdditionalInfo { get; set; } = "";
    }
}
