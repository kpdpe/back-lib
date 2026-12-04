using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Payment.Model
{
    public class SchedulePaymentChargeRequest
    {
        [Newtonsoft.Json.JsonProperty("social_post_id")]
        public string SocialPostID { get; set; } = "";
        [Newtonsoft.Json.JsonProperty("sms_message_id")]
        public string SmsMessageID { get; set; } = "";


        [JsonProperty("schedule_payment_transaction_id")]
        public string SchedulePaymentTransactionID { get; set; } = "";

        [JsonProperty("logical_charge_key")]
        public string LogicalChargeKey { get; set; } = "";

        [JsonProperty("idempotency_key")]
        public string IdempotencyKey { get; set; } = "";

        [JsonProperty("payee_account_id")]
        public string PayeeAccountID { get; set; } = "";

        [JsonProperty("payer_account_id")]
        public string PayerAccountID { get; set; } = "";

        [JsonProperty("payment_source_type")]
        public string PaymentSourceType { get; set; } = "";

        [JsonProperty("payment_source_id")]
        public string PaymentSourceID { get; set; } = "";

        [JsonProperty("payment_source_name")]
        public string PaymentSourceName { get; set; } = "";

        [JsonProperty("amount")]
        public decimal Amount { get; set; }

        [JsonProperty("tip_amount")]
        public decimal TipAmount { get; set; }

        [JsonProperty("payer_cover_amount")]
        public decimal PayerCoverAmount { get; set; }

        [JsonProperty("target_source_id")]
        public string TargetSourceID { get; set; } = "";

        [JsonProperty("target_source_name")]
        public string TargetSourceType { get; set; } = "";

        [JsonProperty("schedule_type")]
        public string ScheduleType { get; set; } = "";

        [JsonProperty("x_reference")]
        public string xReference { get; set; } = "";

        [JsonProperty("app_name")]
        public string Runway { get; set; } = "";

        // required by gateway
        [JsonProperty("discount_amount")]
        public decimal DiscountAmount { get; set; } = 0;

        // required by gateway
        [JsonProperty("is_schedule_payment")]
        public bool IsSchedulePayment { get; set; } = true;

        [JsonProperty("is_pledge_payment")]
        public bool IsPledgePayment { get; set; } = false;

        [JsonProperty("due_date")]
        public string DueDate { get; set; } = "";

        // required by gateway
        [JsonProperty("metadata")]
        public List<KeyValuePair<string, string>> Metadata { get; set; } = new();

        // required by gateway
        [JsonProperty("applied_promo_codes")]
        public List<AppliedPromoCode> AppliedPromoCodes { get; set; } = new();
    }
}
