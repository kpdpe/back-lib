using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Store.Model
{
    public class CheckoutRequest : LambdaRequest
    {
        [JsonProperty("additional_info")]
        public List<DataFieldItem> AdditionalInfo { get; set; } = new();

        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payer_account_id")]
        public string PayerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("order_items")]
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();

        [JsonProperty("shipping_address")]
        public NamedAddress Address { get; set; } = new NamedAddress();

        [JsonProperty("save_address")]
        public bool SaveAddress { get; set; } = false;

        [JsonProperty("email")]
        public string EMail { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("applied_promo_codes")]
        public List<AppliedPromoCode> AppliedPromoCodes { get; set; } = new List<AppliedPromoCode>();

        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
