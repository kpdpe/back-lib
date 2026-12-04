using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ReferralPayoutPolicy
    {
        [JsonProperty("policy_id")]
        public string PolicyID { get; set; } = "";

        [JsonProperty("policy_code")]   
        public string PolicyCode { get; set; } 
            = "default-referral-policy";

        // payout earning window
        [JsonProperty("payout_start_utc")]
        public DateTime? PayoutStartUtc { get; set; }
        
        [JsonProperty("payout_end_utc")]
        public DateTime? PayoutEndUtc { get; set; }

        // commission_earned_date | donation_date | referral_activation_date
        [JsonProperty("payout_window_basis")]
        public string PayoutWindowBasis { get; set; }
            = "commission_earned_date";
        
        [JsonProperty("require_within_payout_window")]
        public bool RequireWithinPayoutWindow { get; set; }
            = true;

        // eligibility rules
        [JsonProperty("require_verified_nonprofit")]
        public bool RequireVerifiedNonprofit { get; set; }
            = true;

        [JsonProperty("require_first_donation")]
        public bool RequireFirstDonation { get; set; }
            = true;

        [JsonProperty("minimum_raised_amount")]
        public decimal MinimumRaisedAmount { get; set; }
            = 0m;
        
        [JsonProperty("minimum_donation_count")]
        public int MinimumDonationCount { get; set; }
            = 1;
        
        [JsonProperty("block_self_referral")]
        public bool BlockSelfReferral { get; set; }
            = true;

        [JsonProperty("require_referrer_account_active")]
        public bool RequireReferrerAccountActive { get; set; }
            = true;

        [JsonProperty("require_referee_account_active")]
        public bool RequireRefereeAccountActive { get; set; }
            = true;

        [JsonProperty("require_no_open_disputes")]  
        public bool RequireNoOpenDisputes { get; set; }
            = true;

        [JsonProperty("require_hold_period_complete")]
        public bool RequireHoldPeriodComplete { get; set; }
            = true;
        
        [JsonProperty("minimum_payout_amount")]
        public decimal MinimumPayoutAmount { get; set; }
            = 50m;
    }
}
