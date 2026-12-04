using Newtonsoft.Json;

namespace ScanPay.DataModel.Model
{
    public class SponsorshipPurchaseSummary
    {
        [JsonProperty("packages", NullValueHandling = NullValueHandling.Ignore)]
        public System.Collections.Generic.List<SponsorshipPurchaseSummary>? Packages { get; set; }
        [JsonProperty("package_name", NullValueHandling = NullValueHandling.Ignore)] public string? PackageName { get; set; }

        [JsonProperty("order_id")] public string OrderID { get; set; } = "";
        [JsonProperty("sponsorship_package_id")] public string SponsorshipPackageID { get; set; } = "";
        [JsonProperty("event_id")] public string EventID { get; set; } = "";
        [JsonProperty("organization_id")] public string OrganizationID { get; set; } = "";
        [JsonProperty("quantity")] public long Quantity { get; set; }
        [JsonProperty("unit_price")] public decimal UnitPrice { get; set; }
        [JsonProperty("base_amount")] public decimal BaseAmount { get; set; }
        [JsonProperty("included_admissions")] public long IncludedAdmissions { get; set; }
        [JsonProperty("payment_state")] public string PaymentState { get; set; } = "";
        [JsonProperty("fulfillment_state")] public string FulfillmentState { get; set; } = "";
    }
}

