using Newtonsoft.Json;

namespace ScanPay.DataModel.Model
{
    public class SponsorshipPurchaseSelection
    {
        // The client creates one UUID per checkout and reuses it for every retry.
        [JsonProperty("order_id")] public string OrderID { get; set; } = "";
        [JsonProperty("event_id")] public string EventID { get; set; } = "";
        [JsonProperty("quantity")] public long Quantity { get; set; } = 1;
        [JsonProperty("sponsor")] public EventSponsor? Sponsor { get; set; }
    }
}

