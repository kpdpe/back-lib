using Enyim.Caching.Memcached.Protocol.Text;
using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class SignupOrder
    {
        [JsonProperty("signup_order_id")]
        public string SignupOrderID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payee_account_id")]
        public string PayeeAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payer_account_id")]
        public string PayerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("total_amount")]
        public decimal TotalAmount { get; set; } = 0M;

        [JsonProperty("tax_amount")]
        public decimal TaxAmount { get; set; } = 0M;

        [JsonProperty("discount_amount")]
        public decimal DiscountAmount { get; set; } = 0M;

        [JsonProperty("app_name")]
        public string AppName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("runway")]
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("applied_promo_codes")]
        public List<AppliedPromoCode>? AppliedPromoCodes { get; set; } = null;

        [JsonProperty("order_number")]
        public string OrderNumber { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Ordered);

        [JsonProperty("transaction_id")]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("x_reference_id")]
        public string xReferenceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        // set once the Complete Order Email (GIVE-2980) has been sent, so each
        // person receives just one reminder
        [JsonProperty("complete_order_email_sent")]
        public bool CompleteOrderEmailSent { get; set; } = false;

        [JsonProperty("complete_order_email_sent_date")]
        public DateTime? CompleteOrderEmailSentDate { get; set; } = null;

        [JsonProperty("additional_info")]
        public List<DataFieldItem>? AdditionalInfo { get; set; } = null;
    }
}
