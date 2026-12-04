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
    public class StoreFrontOrder
    {
        [JsonProperty("print_on_demand_fulfillments", NullValueHandling = NullValueHandling.Ignore)]
        public List<PrintOnDemandFulfillment>? PrintOnDemandFulfillments { get; set; }

        [JsonProperty("additional_info")]
        public List<DataFieldItem> AdditionalInfo { get; set; } = new();

        [JsonProperty("storefront_order_id")]
        public string StoreFrontOrderID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("storefront_order_number")]
        public string StoreFrontOrderNumber { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payee_account_id")]
        public string PayeeAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization")]
        public string Organization { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payer_account_id")]
        public string PayerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("total_amount")]
        public decimal TotalAmount { get; set; } = 0;

        [JsonProperty("tax_amount")]
        public decimal TaxAmount { get; set; } = 0;

        [JsonProperty("shipping_amount")]
        public decimal ShippingAmount { get; set; } = 0;

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("phone")]
        public string Phone { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name_address")]
        public NamedAddress? Address { get; set; } = null;

        [JsonProperty("transaction_id")]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("xreference_id")]
        public string xReferenceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("runway")]
        public string Runway { get; set; } = RunwayType.TypeToString(RunwayType.Type.Development);

        [JsonProperty("app_name")]
        public string AppName { get; set; } = AppNames.NameToString(AppNames.Name.GiveAnywhere);

        [JsonProperty("order_items")]
        public List<StoreFrontOrderItem> Items { get; set; } = new List<StoreFrontOrderItem>();

        [JsonProperty("order_date")]
        public DateTime? OrderDate { get; set; } = null;
        
        [JsonProperty("organization_email")]
        public string OrganizationEmail { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payer_name")]
        public string PayerName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("applied_promo_codes")]
        public List<AppliedPromoCode> AppliedPromoCodes { get; set; } = new List<AppliedPromoCode>();

        [JsonProperty("discount_amount")]
        public decimal DiscountAmount { get; set; } = 0;

        [JsonProperty("tracking_number")]
        public string TrackingNumber { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("require_shipping_address")]
        public bool RequireShippingAddress { get; set; } = true;
    }
}
