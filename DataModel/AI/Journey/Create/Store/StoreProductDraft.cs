using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class StoreProductDraft
    {
        [JsonProperty("product_name")]
        public string ProductName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("headline")]
        public string Headline { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("product_type")]
        public string ProductType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("product_category")]
        public string ProductCategory { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("product_price")]
        public decimal ProductPrice { get; set; }

        [JsonProperty("product_options")]
        public List<StoreProductOption> ProductOptions { get; set; } = new();

        [JsonProperty("inventory_count")]
        public int? InventoryCount { get; set; }

        [JsonProperty("is_recurring")]
        public bool? IsRecurring { get; set; }

        [JsonProperty("billing_frequency")]
        public string BillingFrequency { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("product_audience")]
        public List<string> ProductAudience { get; set; }
            = new();

        [JsonProperty("included_perks")]
        public List<string> IncludedPerks { get; set; }
            = new();

        [JsonProperty("fulfillment_method")]
        public string FulfillmentMethod { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("promotion_plan")]
        public List<StoreProductPromotionItem> PromotionPlan { get; set; }
            = new();

        [JsonProperty("setup_notes")]
        public List<string> SetupNotes { get; set; }
            = new();
    }
}
