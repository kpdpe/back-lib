using Newtonsoft.Json;
using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class SignupOrderItem
    {
        [JsonProperty("signup_order_item_id")]
        public string SignupOrderItemID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("last_update")]
        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0M;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("price")]
        public decimal Price { get; set; } = 0M;

        [JsonProperty("quantity")]
        public long Quantity { get; set; } = 0;

        [JsonProperty("active_class_id")]
        public string ActiveClassID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("active_class_date")]
        public DateTime? ActiveClassDate { get; set; } = null;

        [JsonProperty("class_id")]
        public string ClassID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("class_date")]
        public DateTime? ClassDate { get; set; } = null;

        [JsonProperty("order_id")]
        public string OrderID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("app_name")]
        public string AppName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("runway")]
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("promo_discount")]
        public DiscountCategoryItem? PromoDiscount { get; set; } = null;

        [JsonProperty("promo_code")]
        public string PromoCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payer_account_id")]
        public string PayerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("admissions")]
        public Dictionary<long, Admission> Admissions { get; set; } = new Dictionary<long, Admission>();

        [JsonProperty("additional_info")]
        public List<DataFieldItem> AdditionalInfo { get; set; } = new();
    }

    public class SignedupClassItem
    {
        [JsonProperty("signup_order_item_id")]
        public string SignupOrderItemID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("active_class_id")]
        public string ActiveClassID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("active_class_date")]
        public DateTime? ActiveClassDate { get; set; } = null;

        [JsonProperty("class_id")]
        public string ClassID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("class")]
        public Class? Class { get; set; } = null;

        [JsonProperty("quantity")]
        public long Quantity { get; set; } = 0;

        [JsonProperty("price")]
        public decimal Price { get; set; } = 0;

        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("admissions")]
        public Dictionary<long, Admission>  Admissions{ get; set; } = new Dictionary<long, Admission>();

        [JsonProperty("promo_discount")]
        public DiscountCategoryItem? PromoDiscount { get; set; } = null;

        [JsonProperty("promo_code")]
        public string PromoCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("additional_info")]
        public List<DataFieldItem> AdditionalInfo { get; set; } = new();
    }
}
