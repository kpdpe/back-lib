using Newtonsoft.Json;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class StoreFrontOrderItem
    {
        [JsonProperty("print_on_demand", NullValueHandling = NullValueHandling.Ignore)]
        public PrintOnDemandProduct? PrintOnDemand { get; set; }

        [JsonProperty("storefront_order_item_id")]
        public string StoreFrontOrderItemID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("storefront_order_id")]
        public string StoreFrontOrderID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("quantity")]
        public long Quantity { get; set; } = 0;

        [JsonProperty("price")]
        public decimal Price { get; set; } = 0;

        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0;

        [JsonProperty("storefront_id")]
        public string StoreFrontID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("storefront_item_id")]
        public string StoreFrontItemID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("attribute_fields")]
        public List<KeyValue> AttributeFields { get; set; } = new List<KeyValue>();

        [JsonProperty("runway")]
        public string Runway { get; set; } = RunwayType.TypeToString(RunwayType.Type.Development);

        [JsonProperty("app_name")]
        public string AppName { get; set; } = AppNames.NameToString(AppNames.Name.GiveAnywhere);

        [JsonProperty("promo_discount")]
        public DiscountCategoryItem? PromoDiscount { get; set; } = null;

        [JsonProperty("promo_code")]
        public string PromoCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("require_shipping_address")]
        public bool RequireShippingAddress { get; set; } = true;
    }
}
