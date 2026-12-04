using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ReferralPayoutEligibilityContext
    {
        // -----------------------------
        // Accounts
        // -----------------------------
        [JsonProperty("referrer_account_id")]
        public string ReferrerAccountID { get; set; } = "";

        [JsonProperty("referee_account_id")]    
        public string RefereeAccountID { get; set; } = "";

        // -----------------------------
        // Account Status
        // -----------------------------
        [JsonProperty("referrer_account_active")]   
        public bool ReferrerAccountActive { get; set; }
            = true;
        
        [JsonProperty("referee_account_active")]   
        public bool RefereeAccountActive { get; set; }
            = true;
        
        [JsonProperty("referee_is_verified_nonprofit")]
        public bool RefereeIsVerifiedNonprofit { get; set; }
            = false;

        // -----------------------------
        // Donation Metrics
        // -----------------------------
        [JsonProperty("donation_count")]
        public int DonationCount { get; set; }
            = 0;
        
        [JsonProperty("total_raised_amount")]
        public decimal TotalRaisedAmount { get; set; }
            = 0m;
        
        [JsonProperty("pending_payout_amount")]
        public decimal PendingPayoutAmount { get; set; }
            = 0m;

        // -----------------------------
        // Risk / Fraud
        // -----------------------------
        [JsonProperty("has_open_disputes")]
        public bool HasOpenDisputes { get; set; }
            = false;

        // -----------------------------
        // Hold Period
        // -----------------------------
        [JsonProperty("hold_until_utc")]
        public DateTime? HoldUntilUtc { get; set; }

        // -----------------------------
        // Dates
        // -----------------------------
        [JsonProperty("donation_date_utc")]
        public DateTime DonationDateUtc { get; set; }
            = DateTime.UtcNow;
        
        [JsonProperty("commission_earned_date_utc")]
        public DateTime CommissionEarnedDateUtc { get; set; }
            = DateTime.UtcNow;
        
        [JsonProperty("referral_activation_date_utc")]
        public DateTime? ReferralActivationDateUtc { get; set; }
    }
}
