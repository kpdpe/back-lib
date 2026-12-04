using Newtonsoft.Json;
using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("ReferralBalance")]
    public class ReferralBalanceDb
    {
        [PrimaryKey]
        public string ReferralBalanceID { get; set; } = "";
        // {ReferrerAccountID}#{Currency}

        public string ReferrerAccountID { get; set; } = "";

        public string Currency { get; set; } = "USD";

        public string Runway { get; set; } = "";

        // Money totals
        public decimal PendingAmount { get; set; } = 0;
        public decimal AvailableAmount { get; set; } = 0;
        public decimal RedeemedAmount { get; set; } = 0;
        public decimal ReversedAmount { get; set; } = 0;
        public decimal LifetimeEarnedAmount { get; set; } = 0;

        // Counts
        public long PendingCount { get; set; } = 0;
        public long AvailableCount { get; set; } = 0;
        public long RedeemedCount { get; set; } = 0;
        public long ReversedCount { get; set; } = 0;

        // Audit
        public string LastCommissionID { get; set; } = "";
        public string LastRedemptionID { get; set; } = "";
        public string LastAdjustmentID { get; set; } = "";

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
        public DateTime CreateDate { get; set; } = DateTime.UtcNow;
    }
}
