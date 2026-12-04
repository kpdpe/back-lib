using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ReferralCommissionSettings
    {
        // enforce account verification before payout
        [JsonProperty("payout_account_verification")]
        public bool PayoutAccountVerification { get; set; } = false;

        // weekly, biweekly, monthly, quarterly, yearly
        [JsonProperty("payout_frequency")]
        public string PayoutFrequency { get; set; } = "monthly";

        // payout threshold for referral commission payout
        [JsonProperty("payout_threshold")]
        public decimal PayoutThreshold{ get; set; } = 50;

        // risk threshold for referral commission payout - require manual review
        // for payouts above this threshold
        [JsonProperty("risk_threshold")]
        public decimal RiskThreshold { get; set; } = 500;

        // hold period for referral commission payout - minimize risk of chargebacks and fraud
        [JsonProperty("hold_period")]
        public int HoldPeriod { get; set; } = 30;
    }
}
