using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;

namespace ScanPay.DataModel.Model
{
    [Alias("ReferralCommission")]
    public class ReferralCommissionDb
    {
        [PrimaryKey]
        public string CommissionID { get; set; } = DefaultValue.EMPTY_STRING;

        [Index]
        public string SourceTransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [Index]
        public string ReferrerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [Index]
        public string RefereeAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public string RefereeAccountName { get; set; } = DefaultValue.EMPTY_STRING;


        public string SourceTransactionType { get; set; } = DefaultValue.EMPTY_STRING;
        
        public string SourceTransactionTypeID { get; set; } = DefaultValue.EMPTY_STRING;

        public string SourceTransactionNumber { get; set; } = DefaultValue.EMPTY_STRING;

        public string ReferralCode { get; set; } = DefaultValue.EMPTY_STRING;

        public string ProgramID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ProgramName { get; set; } = DefaultValue.EMPTY_STRING;

        public string ProgramCode { get; set; } = string.Empty;

        public string SubscriptionID { get; set; } = DefaultValue.EMPTY_STRING;
        public long BillingCycleNumber { get; set; } = 0;

        public decimal GrossAmount { get; set; } = 0m;

        public decimal BaseAmount { get; set; } = 0m;

        public decimal PlatformFeeAmount { get; set; } = 0m;
        public decimal CommissionAmount { get; set; } = 0m;
        public decimal CommissionRate { get; set; } = 0m;

        public string Status { get; set; } = ReferralCommissionStatus.Pending;

        public DateTime EarnedDate { get; set; } = DefaultValue.UtcNow();
        public DateTime? AvailableDate { get; set; } = null;
        public DateTime? PaidDate { get; set; } = null;

        public string JournalTransactionID { get; set; } = DefaultValue.EMPTY_STRING;
        public string ReversalTransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();
        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        public string RedemptionID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime? RedemptionDate { get; set; } = null;

        public string Currency { get; set; } = "USD";

        public string CommissionType { get; set; } = ReferralCommissionType.PlatformFee;

        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        // -----------------------------------------
        // Policy / Eligibility
        // -----------------------------------------

        [Index]
        public string PayoutPolicyID { get; set; } = DefaultValue.EMPTY_STRING;

        public string PolicyCode { get; set; } = DefaultValue.EMPTY_STRING;

        // pending | eligible | scheduled | paid | blocked | reversed
        [Index]
        public string EligibilityStatus { get; set; }
            = "pending";

        // human readable reason
        public string EligibilityReason { get; set; } = DefaultValue.EMPTY_STRING;

        // serialized failed/passed rules
        public string EligibilityDetailsJson { get; set; } = DefaultValue.EMPTY_STRING;

        // audit timestamps
        public long UpdateDateEpochMs { get; set; }
    }
}