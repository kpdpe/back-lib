using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ReferralEligibilityContext
    {
        [JsonProperty("referrer_account_id")]
        public string ReferrerAccountID { get; set; } = "";

        [JsonProperty("referee_account_id")]
        public string RefereeAccountID { get; set; } = "";

        [JsonProperty("referrer_account_active")]
        public bool ReferrerAccountActive { get; set; }

        [JsonProperty("referee_account_active")]
        public bool RefereeAccountActive { get; set; }

        [JsonProperty("referee_is_verified_nonprofit")]
        public bool RefereeIsVerifiedNonprofit { get; set; }

        [JsonProperty("donation_count")]
        public int DonationCount { get; set; }
        
        [JsonProperty("total_raised_amount")]
        public decimal TotalRaisedAmount { get; set; }

        [JsonProperty("has_open_disputes")]
        public bool HasOpenDisputes { get; set; }

        [JsonProperty("pending_payout_amount")]
        public decimal PendingPayoutAmount { get; set; }
        
        [JsonProperty("hold_until_utc")]    
        public DateTime HoldUntilUtc { get; set; }

        [JsonProperty("donation_date_utc")]
        public DateTime DonationDateUtc { get; set; }

        [JsonProperty("commission_earned_date_utc")]
        public DateTime CommissionEarnedDateUtc { get; set; }
        
        [JsonProperty("referral_activation_date_utc")]  
        public DateTime? ReferralActivationDateUtc { get; set; }
    }
}
