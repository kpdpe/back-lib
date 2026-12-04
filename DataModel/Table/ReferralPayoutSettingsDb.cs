using ServiceStack.DataAnnotations;
using System;

namespace ScanPay.DataModel.Model
{
    [Alias("ReferralPayoutSettings")]
    public class ReferralPayoutSettingsDb
    {
        [PrimaryKey]
        public string ReferrerAccountID { get; set; } = "";

        public bool AutoPayoutEnabled { get; set; } = true;

        public string PayoutFrequency { get; set; } = "monthly";
        // weekly | biweekly | monthly | manual_only

        public decimal MinimumPayoutAmount { get; set; } = 50m;

        public string PreferredCurrency { get; set; } = "USD";

        public string Runway { get; set; } = "";

        public DateTime CreateDate { get; set; } = DateTime.UtcNow;
        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
    }
}