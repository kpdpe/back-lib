using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Payment.Model
{
    public class SchedulePayment
    {
        [Newtonsoft.Json.JsonProperty("social_post_id")]
        public string SocialPostID { get; set; } = "";
        [Newtonsoft.Json.JsonProperty("sms_message_id")]
        public string SmsMessageID { get; set; } = "";


        [JsonProperty("schedule_payment_id")]
        public string SchedulePaymentID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("start_date")]
        public DateTime? StartDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("end_date")]
        public DateTime? EndDate { get; set; } = null;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payee_account_id")]
        public string PayeeAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payee_account_name")]
        public string PayeeAccountName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payer_account_id")]
        public string PayerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("contact_id")]
        public string DonorContactID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("target_source_id")]
        public string TargetSourceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("target_source_name")]
        public string TargetSourceName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("target_source_type")]
        public string TargetSourceType { get; set; } = TransactionType.TypeToString(TransactionType.Type.Donate);

        [JsonProperty("payment_source_type")]
        public string PaymentSourceType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_source_id")]
        public string PaymentSourceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_source_name")]
        public string PaymentSourceName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email_link")]
        public bool? EmailLink { get; set; } = null;

        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0;

        [JsonProperty("tip_amount")]
        public decimal TipAmount { get; set; } = 0;

        [JsonProperty("payer_cover_amount")]
        public decimal PayerCoverAmount { get; set; } = 0;

        [JsonProperty("payer_cover_fees")]
        public bool PayerCoverFees { get; set; } = false;


        [JsonProperty("tip_percent")]
        public decimal TipPercent { get; set; } = 0;

        [JsonProperty("frequency")]
        public string Frequency { get; set; } = RecurringFrequency.FrequencyToString(RecurringFrequency.Frequency.Monthly);

        [JsonProperty("processor")]
        public string Processor { get; set; } = ProcessorType.TypeToString(ProcessorType.Type.Stripe);

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Created);

        [JsonProperty("app_name")]
        public string AppName { get; set; } = AppNames.NameToString(AppNames.Name.GiveAnywhere);

        [JsonProperty("runway")]
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("schedule_type")]
        public string ScheduleType { get; set; } = SchedulePaymentType.TypeToString(SchedulePaymentType.Type.Donation);

        [JsonProperty("campaign")]
        public string Campaign { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("due_date")]
        public DateTime? DueDate { get; set; } = null;

        // next payment due id -- id into the SchedulePaymentTransaction table
        [JsonProperty("next_due_payment_id")]
        public string NextDuePaymentID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
