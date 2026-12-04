using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ScanPay.DataModel.Model
{
    public class AppliedPromoCode
    {
        // which category
        [JsonProperty("category")]
        public string Category { get; set; } = DefaultValue.EMPTY_STRING;

        // each applicable category item
        [JsonProperty("discount_category_items")]
        public List<DiscountCategoryItem> DiscountCategoryItems { get; set; } = new List<DiscountCategoryItem>();

        // the applied promo
        [JsonProperty("promo_code")]
        public string PromoCode { get; set; } = DefaultValue.EMPTY_STRING;

        // the applied promo
        [JsonProperty("promo_code_id")]
        public string PromoCodeID { get; set; } = DefaultValue.EMPTY_STRING;

        // overall discount amount
        [JsonProperty("discount_amount")]
        public decimal DiscountAmount { get; set; } = 0;
    }
}
