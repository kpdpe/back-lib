using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class RaffleEventTicket
    {
        // Computed from the persisted server quote, never accepted as pricing input.
        public decimal PurchaseTotal() => string.IsNullOrWhiteSpace(BundleID)
            ? checked(Price * Quantity) : LineTotal;

        [JsonProperty("bundle_id")] public string BundleID { get; set; } = "";
        [JsonProperty("bundle_name")] public string BundleName { get; set; } = "";
        [JsonProperty("bundle_quantity"), JsonConverter(typeof(WholeRaffleQuantityConverter))] public long BundleQuantity { get; set; }
        [JsonProperty("entries_per_bundle")] public int EntriesPerBundle { get; set; }
        [JsonProperty("bundle_price")] public decimal BundlePrice { get; set; }
        [JsonProperty("line_total")] public decimal LineTotal { get; set; }

        [JsonProperty("event_id")]
        public string EventID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("event")]
        public Event? Event { get; set; } = null;

        [JsonProperty("prize_id")]
        public string PrizeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("quantity")]
        public long Quantity { get; set; } = 0;

        [JsonProperty("price")]
        public decimal Price { get; set; } = 0;

        [JsonProperty("tickets")]
        public List<RaffleTicket>? Tickets { get; set; } = null;
    }
}
