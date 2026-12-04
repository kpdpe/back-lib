using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class TicketOrder
    {
        [JsonProperty("sponsor_logo_manage_url", NullValueHandling = NullValueHandling.Ignore)]
        public string? SponsorLogoManageUrl { get; set; }

        [JsonProperty("sponsorship_purchase", NullValueHandling = NullValueHandling.Ignore)]
        public SponsorshipPurchaseSummary? SponsorshipPurchase { get; set; } = null;

        [JsonProperty("ticket_order_id")]
        public string TicketOrderID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ticket_order_number")]
        public string TicketOrderNumber { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payee_account_id")]
        public string PayeeAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payer_account_id")]
        public string PayerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("total_amount")]
        public decimal TotalAmount { get; set; } = 0;

        [JsonProperty("tax_amount")]
        public decimal TaxAmount { get; set; } = 0;

        [JsonProperty("discount_amount")]
        public decimal DiscountAmount { get; set; } = 0;

        [JsonProperty("applied_promo_codes")]
        public List<AppliedPromoCode> AppliedPromoCodes { get; set; } = new List<AppliedPromoCode>();

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction_id")]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("xreference_id")]
        public string xReferenceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("date")]
        public DateTime Date{ get; set; } = DateTime.UtcNow;

        [JsonProperty("order_number")]
        public string OrderNumber { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("additional_info")]
        public List<DataFieldItem> AdditionalInfo { get; set; } = new();
    }
}
