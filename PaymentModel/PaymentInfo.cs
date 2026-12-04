using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Processor.Model;
using ScanPay.Utility.Model;
using System.Collections.Generic;


namespace ScanPay.Payment.Model
{
    public class PaymentInfo 
    {
        [Newtonsoft.Json.JsonProperty("social_post_id")]
        public string SocialPostID { get; set; } = "";
        [Newtonsoft.Json.JsonProperty("sms_message_id")]
        public string SmsMessageID { get; set; } = "";


        [JsonProperty("additional_information_version")]
        public string AdditionalInformationVersion { get; set; } = "";

        [JsonProperty("additional_info")]
        public List<DataFieldItem> AdditionalInfo { get; set; } = new();

        [JsonProperty("measurement_session_id", NullValueHandling = NullValueHandling.Ignore)]
        public string MeasurementSessionID { get; set; } = null;

        [JsonProperty("amount")]
        public decimal Amount { get; set; }

        [JsonProperty("fee_amount")]
        public decimal FeeAmount { get; set; }

        [JsonProperty("tip_amount")]
        public decimal TipAmount { get; set; }

        [JsonProperty("processor")]
        public string Processor { get; set; } = string.Empty;

        [JsonProperty("payment_type")]
        public string PaymentType { get; set; } = string.Empty;

        [JsonProperty("source_id")]
        public string SourceID { get; set; } = string.Empty;

        [JsonProperty("payee_account_id")]
        public string PayeeAccountID { get; set; } = string.Empty;

        [JsonProperty("payer_account_id")]
        public string PayerAccountID { get; set; } = string.Empty;

        [JsonProperty("payer_name")]
        public string PayerName { get; set; } = string.Empty;

        [JsonProperty("payer_email")]
        public string PayerEmail { get; set; } = string.Empty;

        [JsonProperty("payer_zip")]
        public string PayerZip { get; set; } = string.Empty;

        [JsonProperty("payment_intent_id")]
        public string PaymentIntentID { get; set; } = string.Empty;

        [JsonProperty("existing_payment_source")]
        public bool ExistingPaymentSource { get; set; }

        [JsonProperty("future_use")]
        public bool FutureUse { get; set; }

        [JsonProperty("recurring")]
        public bool Recurring { get; set; }

        [JsonProperty("pledge")]
        public bool Pledge { get; set; }

        [JsonProperty("payer_cover_amount")]
        public bool PayerCoverAmount { get; set; }
        
        [JsonProperty("applied_promo_codes")]
        public List<AppliedPromoCode> AppliedPromoCodes { get; set; } = new();
        
        [JsonProperty("discount_amount")]
        public decimal DiscountAmount { get; set; }

        // NEW
        [JsonProperty("idempotency_key")]
        public string IdempotencyKey { get; set; } = string.Empty;

        [JsonProperty("schedule_payment_transaction_id")]
        public string SchedulePaymentTransactionID { get; set; } = string.Empty;

        [JsonProperty("logical_charge_key")]
        public string LogicalChargeKey { get; set; } = string.Empty;

        [JsonProperty("due_date")]
        public string DueDate { get; set; } = string.Empty;

        [JsonProperty("schedule_type")]
        public string ScheduleType { get; set; } = string.Empty;

        [JsonProperty("payment_source_name")]
        public string PaymentSourceName { get; set; } = string.Empty;
        
        [JsonProperty("schedule_payment_id")]
        public string SchedulePaymentID { get; set; } = string.Empty;

        [JsonProperty("notes")]
        public string Notes { get; set; } = string.Empty;

        [JsonProperty("paypal_commerce_payment")]
        public PayPalCommercePayment PayPalCommercePayment { get; set; } = null;
    }
}
