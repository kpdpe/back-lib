using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;

namespace ScanPay.PromoCode.Model
{
    public class ComputeDiscountResponse : LambdaResponse
    {
        // id of the nonprofit
        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        // store, event, raffle, auction, or organization
        [JsonProperty("category")]
        public string Category { get; set; } = DefaultValue.EMPTY_STRING;

        // storefront_id, event_id, raffle_id, auction_id,...,etc 
        [JsonProperty("discount_category_items")]
        public List<DiscountCategoryItem> DiscountCategoryItems { get; set; } = new List<DiscountCategoryItem>();

        [JsonProperty("promo_code")]
        public string PromoCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("promo_code_id")]
        public string PromoCodeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("promo_description")]
        public string PromoDescription { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("discount_amount")]
        public decimal DiscountAmount { get; set; } = 0;

        [JsonProperty("promo_code_type")]
        public string PromoCodeType { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
