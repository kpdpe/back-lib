using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class StoreInventoryFieldItem
    {
        [JsonProperty("key_values")]
        public List<KeyValue> Fields { get; set; } = new List<KeyValue>();

        [JsonProperty("threshold")]
        public long Threshold { get; set; } = 0;

        [JsonProperty("number_on_hand")]
        public long NumberOnHand { get; set; } = 0;
    }

    public class StoreFrontItem
    {
        [JsonProperty("print_on_demand", NullValueHandling = NullValueHandling.Ignore)]
        public PrintOnDemandProduct? PrintOnDemand { get; set; }

        [JsonProperty("storefront_item_id")]
        public string StoreFrontItemID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("storefront_id")]
        public string StoreFrontID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("image")]
        public string Image { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("image_uri")]
        public string ImageUri { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("image_url")]
        public string ImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("price")]
        public decimal Price { get; set; } = decimal.Zero;

        [JsonProperty("manage_inventory")]
        public bool ManageInventory { get; set; } = false;

        [JsonProperty("minimum_allow")]
        public long MinimumNumberAllow { get; set; } = 0;

        [JsonProperty("maximum_allow")]
        public long MaximumNumberAllow { get; set; } = 0;

        [JsonProperty("number_on_hand")]
        public long NumberOnHand { get; set; } = 0;

        [JsonProperty("has_attributes")]
        public bool HasAttributes { get; set; } = false;

        [JsonProperty("storefront_item_attributes")]
        public List<StoreFrontItemAttribute> Attributes { get; set; } = new List<StoreFrontItemAttribute>();

        [JsonProperty("inventory_field_items")]
        public List<StoreInventoryFieldItem>? InventoryFieldItems { get; set; } = null;

        [JsonProperty("require_shipping_address")]
        // require shipping address
        public bool RequireShippingAddress { get; set; } = true;
    }

    public class OrderItem
    {
        [JsonProperty("storefront_id")]
        public string StoreFrontID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("storefront_item_id")]
        public string StoreFrontItemID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("quantity")]
        public long Quantity { get; set; } = 0;

        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        // list of selected attribute fields - where items = <attribute name, label>
        [JsonProperty("storefront_item_attribute_fields")]
        public List<KeyValue> AttributeFields { get; set; } = new List<KeyValue>();
    }
}
