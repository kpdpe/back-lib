using ScanPay.Utility.Model;
using System.Collections.Generic;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;


namespace ScanPay.PromoCode.Model
{
    public class ValidateCodeResponse : LambdaResponse
    {
        [JsonProperty("promo_code")]
        public string PromoCode { get; set; } = DefaultValue.EMPTY_STRING;

        // % or fixed_amount
        [JsonProperty("discount_type")]
        public string DiscountType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("fixed_amount_value")]
        public decimal FixedAmountValue { get; set; } = 0;

        [JsonProperty("percent_value")]
        public int PercentValue { get; set; } = 0;

        // store, event, raffle, auction, or organization
        [JsonProperty("category")]
        public string Category { get; set; } = DefaultValue.EMPTY_STRING;

        // storefront_id, event_id, raffle_id, auction_id,...,etc 
        [JsonProperty("category_items")]
        public List<PromoCodeCategoryItem> CategoryItems { get; set; } = new List<PromoCodeCategoryItem>();

        [JsonProperty("category_groups")]
        public List<PromoCodeCategoryGroup> CategoryGroups { get; set; } = new List<PromoCodeCategoryGroup>();
    }
}
