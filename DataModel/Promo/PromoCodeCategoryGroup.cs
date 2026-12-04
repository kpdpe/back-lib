using System.Collections.Generic;
using Newtonsoft.Json;
using ScanPay.Utility.Model;

namespace ScanPay.DataModel.Model
{
    public class PromoCodeCategoryGroup
    {
        [JsonProperty("category")]
        public string Category { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("category_items")]
        public List<PromoCodeCategoryItem> CategoryItems { get; set; } = new List<PromoCodeCategoryItem>();

        // promo code attributes 
        [JsonProperty("code_attributes")]
        public PromoCodeAttributes? CodeAttributes { get; set; } = null;
    }
}
