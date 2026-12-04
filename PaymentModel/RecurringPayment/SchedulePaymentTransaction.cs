using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model.AWS;

namespace ScanPay.Payment.Model
{
    // for now just allow updating these two data elements -- add as needed. 

    public class SchedulePaymentTransaction
    {
        [JsonProperty("schedule_payment_transaction_id")]
        public string SchedulePaymentTransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("processed_date")]
        public DateTime? ProcessedDate { get; set; } = null;

        [JsonProperty("previous_due_date")]
        public string PreviousDueDate { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("schedule_due_date")]
        public DateTime? ScheduleDueDate { get; set; } = null;

        [JsonProperty("schedule_payment_id")]
        public string SchedulePaymentID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("target_source_id")]
        public string TargetSourceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("target_source_name")]
        public string TargetSourceName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("target_source_type")]
        public string TargetSourceType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payee_account_id")]
        public string PayeeAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payer_account_id")]
        public string PayerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0;

        [JsonProperty("credit_amount_applied")]
        public Dictionary<string, decimal> CreditAmountApplied { get; set; } = new Dictionary<string, decimal>()
                { {RunwayType.TypeToString(RunwayType.Type.Dev), 0}, {RunwayType.TypeToString(RunwayType.Type.Prod), 0}, {RunwayType.TypeToString(RunwayType.Type.Development), 0}};

        [JsonProperty("tip_amount")]
        public decimal TipAmount { get; set; } = 0;

        [JsonProperty("payer_cover_amount")]
        public decimal PayerCoverAmount { get; set; } = 0;

        [JsonProperty("x_reference")]
        public string xReference { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Scheduled);

        [JsonProperty("status_reason")]
        public string StatusReason { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_source_type")]
        public string PaymentSourceType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_source_id")]
        public string PaymentSourceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_source_name")]
        public string PaymentSourceName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("app_name")]
        public string AppName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("runway")]
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction_id")]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("schedule_type")]
        public string ScheduleType { get; set; } = SchedulePaymentType.TypeToString(SchedulePaymentType.Type.Donation);

        [JsonProperty("require_action")]
        public string RequireAction { get; set; } = RequireActionType.TypeToString(RequireActionType.Type.None);

        [JsonProperty("require_action_reason")]
        public string RequireActionReason { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("from_schedule_payment_transaction_id")]
        public string FromSchedulePaymentTransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email_link")]
        public bool? EmailLink { get; set; } = null;

        [JsonProperty("due_date")]
        public string DueDate { get; set; } = DefaultValue.EMPTY_STRING;

        // NEW: claim / lease fields
        [JsonProperty("processing_lease_id")]
        public string ProcessingLeaseID { get; set; } = DefaultValue.EMPTY_STRING;

        // the date time when the processor has started processing this transaction, used in conjunction with ProcessingLeaseID to determine if a transaction is being processed and to handle stale locks
        [JsonProperty("processing_started_date")]
        public DateTime? ProcessingStartedDate { get; set; } = null;

        // the date time when the processor has completed processing this transaction, used for tracking and debugging purposes
        [JsonProperty("processing_completed_date")]
        public DateTime? ProcessingCompletedDate { get; set; } = null;

        // the date time when the lease expires, at which point the lease is considered stale and can be picked up by another processor
        [JsonProperty("processing_expired_date")] 
        public DateTime? ProcessingExpireDate { get; set; } = null;

        // NEW: retry / idempotency fields
        [JsonProperty("attempt_count")] 
        public int AttemptCount { get; set; } = 0;

        [JsonProperty("last_attempt_date")] 
        public DateTime? LastAttemptDate { get; set; } = null;

        [JsonProperty("idempotency_key")] 
        public string IdempotencyKey { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("external_status")] 
        public string ExternalStatus { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("failure_code")] 
        public string FailureCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("failure_message")] 
        public string FailureMessage { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
