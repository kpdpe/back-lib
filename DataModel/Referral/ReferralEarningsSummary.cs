using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ReferralEarningsSummary
    {
        [JsonProperty("total_earned")]
        public decimal TotalEarned { get; set; }

        [JsonProperty("pending")]
        public decimal Pending { get; set; }

        [JsonProperty("approved")]
        public decimal Approved { get; set; }

        [JsonProperty("payable")]
        public decimal Payable { get; set; }

        [JsonProperty("paid_out")]
        public decimal PaidOut { get; set; }

        [JsonProperty("reversed")]
        public decimal Reversed { get; set; }

        [JsonProperty("currency")]
        public string Currency { get; set; } = "USD";

        [JsonProperty("commission_count")]
        public int CommissionCount { get; set; }

        [JsonProperty("pending_count")]
        public int PendingCount { get; set; }

        [JsonProperty("payable_count")]
        public int PayableCount { get; set; }

        [JsonProperty("paid_count")]
        public int PaidCount { get; set; }

        [JsonProperty("next_payout_amount")]
        public decimal NextPayoutAmount { get; set; }

        [JsonProperty("next_payout_date")]
        public DateTime? NextPayoutDate { get; set; }

        [JsonProperty("available")]
        public decimal Available { get; set; }

        [JsonProperty("available_count")]
        public int AvailableCount { get; set; }

        [JsonProperty("require_onboarding")]
        public bool RequireOnboarding { get; set; } = true;

    }
}
