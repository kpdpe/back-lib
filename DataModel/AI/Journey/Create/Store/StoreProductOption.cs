using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public class StoreProductOption
    {
        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("label")]
        public string Label { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("price")]
        public decimal Price { get; set; }

        [JsonProperty("inventory_count")]
        public int? InventoryCount { get; set; }

        [JsonProperty("is_recurring")]
        public bool? IsRecurring { get; set; }

        [JsonProperty("billing_frequency")]
        public string BillingFrequency { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("included_perks")]
        public List<string> IncludedPerks { get; set; } = new();
    }
}
