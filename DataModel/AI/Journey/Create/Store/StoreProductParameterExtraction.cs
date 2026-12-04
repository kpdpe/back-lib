using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class StoreProductParameterExtraction
    {
        [JsonProperty("product_type")]
        public string ProductType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("product_name")]
        public string ProductName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("product_audience")]
        public List<string> ProductAudience { get; set; } =new();

        [JsonProperty("product_price")]
        public decimal? ProductPrice { get; set; }

        [JsonProperty("product_options")]
        public List<StoreProductOption> ProductOptions { get; set; } = new();

        [JsonProperty("product_category")]
        public string ProductCategory { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("inventory_count")]
        public int? InventoryCount { get; set; }

        [JsonProperty("is_recurring")]
        public bool? IsRecurring { get; set; }

        [JsonProperty("billing_frequency")]
        public string BillingFrequency { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("includes_perks")]
        public List<string> IncludesPerks { get; set; } = new();

        [JsonProperty("product_description")]
        public string ProductDescription { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("fulfillment_method")]
        public string FulfillmentMethod { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
