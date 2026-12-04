using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    [Alias("SchedulePaymentTransaction")]
    public class SchedulePaymentTransactionDb
    {
        [PrimaryKey]
        public string SchedulePaymentTransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();
        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        public DateTime? ProcessedDate { get; set; } = null;

        // format yyyy-MM-dd
        public string PreviousDueDate { get; set; } = DefaultValue.EMPTY_STRING;

        public string DueDate { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime? ScheduleDueDate { get; set; } = null;

        public string SchedulePaymentID { get; set; } = DefaultValue.EMPTY_STRING;

        // NEW: deterministic unique key for this logical occurrence
        public string LogicalChargeKey { get; set; } = DefaultValue.EMPTY_STRING;

        public string TargetSourceID { get; set; } = DefaultValue.EMPTY_STRING;

        public string TargetSourceName { get; set; } = DefaultValue.EMPTY_STRING;

        public string TargetSourceType { get; set; } = DefaultValue.EMPTY_STRING;
        public string PayeeAccountID { get; set; } = DefaultValue.EMPTY_STRING;
        public string PayerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public decimal Amount { get; set; } = 0;

        public Dictionary<string, decimal> CreditAmountApplied { get; set; } =
            new Dictionary<string, decimal>()
            {
                { RunwayType.TypeToString(RunwayType.Type.Dev), 0 },
                { RunwayType.TypeToString(RunwayType.Type.Prod), 0 },
                { RunwayType.TypeToString(RunwayType.Type.Development), 0 }
            };

        public decimal TipAmount { get; set; } = 0;

        public decimal PayerCoverAmount { get; set; } = 0;

        public string xReference { get; set; } = DefaultValue.EMPTY_STRING;

        public string StatusState { get; set; } = TransactionStatus.StatusToString(TransactionStatus.Status.Scheduled);

        public string StatusReason { get; set; } = DefaultValue.EMPTY_STRING;

        public string PaymentSourceType { get; set; } = DefaultValue.EMPTY_STRING;

        public string PaymentSourceID { get; set; } = DefaultValue.EMPTY_STRING;

        public string PaymentSourceName { get; set; } = DefaultValue.EMPTY_STRING;

        public string AppName { get; set; } = DefaultValue.EMPTY_STRING;
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        // final processed transaction id in your system
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ScheduleType { get; set; } = SchedulePaymentType.TypeToString(SchedulePaymentType.Type.Donation);

        public string RequireAction { get; set; } = RequireActionType.TypeToString(RequireActionType.Type.None);

        public string RequireActionReason { get; set; } = DefaultValue.EMPTY_STRING;

        public bool EmailLink { get; set; } = false;

        // lineage/reference
        public string FromSchedulePaymentTransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        // NEW: claim / lease fields
        public string ProcessingLeaseID { get; set; } = DefaultValue.EMPTY_STRING;

        // the date time when the processor has started processing this transaction, used in conjunction with ProcessingLeaseID to determine if a transaction is being processed and to handle stale locks
        public DateTime? ProcessingStartedDate { get; set; } = null;

        // the date time when the processor has completed processing this transaction, used for tracking and debugging purposes
        public DateTime? ProcessingCompletedDate { get; set; } = null;

        // the date time when the lease expires, at which point the lease is considered stale and can be picked up by another processor
        public DateTime? ProcessingExpireDate { get; set; } = null;

        // NEW: retry / idempotency fields
        public int AttemptCount { get; set; } = 0;

        public DateTime? LastAttemptDate { get; set; } = null;

        public string IdempotencyKey { get; set; } = DefaultValue.EMPTY_STRING;

        public string ExternalStatus { get; set; } = DefaultValue.EMPTY_STRING;

        public string FailureCode { get; set; } = DefaultValue.EMPTY_STRING;

        public string FailureMessage { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
