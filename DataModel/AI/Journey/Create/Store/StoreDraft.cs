using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class StoreDraft
    {
        [JsonProperty("store_name")]
        public string StoreName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("headline")]
        public string Headline { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("store_purpose")]
        public string StorePurpose { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("store_audience")]
        public List<string> StoreAudience { get; set; }
            = new();

        [JsonProperty("store_category")]
        public string StoreCategory { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("recommended_product_categories")]
        public List<string> RecommendedProductCategories { get; set; }
            = new();

        [JsonProperty("promotion_plan")]
        public List<StorePromotionItem> PromotionPlan { get; set; }
            = new();

        [JsonProperty("setup_notes")]
        public List<string> SetupNotes { get; set; }
            = new();
    }
}
