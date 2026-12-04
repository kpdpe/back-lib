using Newtonsoft.Json;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public class PrintOnDemandProduct
    {
        // Empty dictionary explicitly opts back into local fulfillment. Null product preserves legacy behavior.
        [JsonProperty("variants")]
        public Dictionary<string, string> Variants { get; set; } = new();
    }

    public class PrintOnDemandLine
    {
        public string ExternalID { get; set; } = "";
        public string VariantID { get; set; } = "";
        public long Quantity { get; set; }
    }

    // Immutable checkout snapshot. One group per provider, independent of later catalog edits.
    public class PrintOnDemandOrder
    {
        public string Provider { get; set; } = "";
        public string StoreID { get; set; } = "";
        public NamedAddress? ShippingAddress { get; set; }
        public string Email { get; set; } = "";
        public List<PrintOnDemandLine> Items { get; set; } = new();
    }

    public class PrintOnDemandFulfillment
    {
        [JsonProperty("provider")]
        public string Provider { get; set; } = "";
        [JsonProperty("order_id")]
        public string OrderID { get; set; } = "";
        // Normalized statuses: submitted, processing, on_hold, fulfilled, canceled, failed.
        [JsonProperty("status")]
        public string Status { get; set; } = "";
        [JsonProperty("provider_status")]
        public string ProviderStatus { get; set; } = "";
        [JsonProperty("tracking_urls")]
        public List<string> TrackingUrls { get; set; } = new();
    }
}
