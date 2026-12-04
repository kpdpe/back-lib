using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;

namespace ScanPay.DataModel.Model
{
    [Alias("ReferralPayoutPolicy")]
    public class ReferralPayoutPolicyDb
    {
        [PrimaryKey]
        public string PolicyID { get; set; }
            = DefaultValue.EMPTY_STRING;

        // -----------------------------------------
        // Business identifier
        // -----------------------------------------
        [Index]
        public string PolicyCode { get; set; }
            = DefaultValue.EMPTY_STRING;

        public string PolicyName { get; set; }
            = DefaultValue.EMPTY_STRING;

        public string Description { get; set; }
            = DefaultValue.EMPTY_STRING;

        public string StatusState { get; set; }
            = StatusStateType.StatusToString(
                StatusStateType.Type.Active);

        // -----------------------------------------
        // Policy targeting
        // -----------------------------------------

        // Applies to one referrer
        [Index]
        public string ReferrerAccountID { get; set; }
            = DefaultValue.EMPTY_STRING;

        // Applies to an entire program
        [Index]
        public string ProgramID { get; set; }
            = DefaultValue.EMPTY_STRING;

        // Effective period
        public long EffectiveStartEpochMs { get; set; }
            = 0;

        public long? EffectiveEndEpochMs { get; set; }
            = null;

        // -----------------------------------------
        // Payout earning window
        // -----------------------------------------
        public long? PayoutStartEpochMs { get; set; }

        public long? PayoutEndEpochMs { get; set; }

        public string PayoutWindowBasis { get; set; }
            = "commission_earned_date";

        public bool? RequireWithinPayoutWindow { get; set; }
            = true;

        // Opt-in elapsed-day earning duration for referral_start_date or
        // referral_activation_date; zero retains legacy fixed-window behavior.
        public int PayoutWindowDays { get; set; } = 0;

        // -----------------------------------------
        // Enforcement rules
        // -----------------------------------------
        public bool? RequireVerifiedNonprofit { get; set; }
            = true;

        public bool? RequireFirstDonation { get; set; }
            = true;

        public decimal MinimumRaisedAmount { get; set; }
            = 0m;

        public int MinimumDonationCount { get; set; }
            = 1;

        public bool? BlockSelfReferral { get; set; }
            = true;

        public bool? RequireReferrerAccountActive { get; set; }
            = true;

        public bool? RequireRefereeAccountActive { get; set; }
            = true;

        public bool? RequireNoOpenDisputes { get; set; }
            = true;

        public bool? RequireHoldPeriodComplete { get; set; }
            = true;

        public decimal MinimumPayoutAmount { get; set; }
            = 50m;

        public int HoldDays { get; set; }
            = 30;

        // -----------------------------------------
        // Audit
        // -----------------------------------------
        public long CreateDateEpochMs { get; set; }

        public long UpdateDateEpochMs { get; set; }

        public string Runway { get; set; }
            = DefaultValue.EMPTY_STRING;
    }
}
