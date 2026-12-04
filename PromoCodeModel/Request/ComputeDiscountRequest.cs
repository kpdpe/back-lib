using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;

namespace ScanPay.PromoCode.Model
{
    public class ComputeDiscountRequest : LambdaRequest
    {
        // id of the nonprofit
        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        // store, event, raffle, auction, or organization
        [JsonProperty("category")]
        public string Category { get; set; } = DefaultValue.EMPTY_STRING;

        // storefront_id, event_id, raffle_id, auction_id,...,etc 
        [JsonProperty("category_items")]
        public List<CategoryItem> CategoryItems { get; set; } = new List<CategoryItem>();

        // promo code
        [JsonProperty("promo_code")]
        public string PromoCode { get; set; } = DefaultValue.EMPTY_STRING;

        // price - if category items are not provided, a simple platform discount lookup 
        [JsonProperty("price_amount")]
        public decimal PriceAmount { get; set; } = 0;
    }
}
