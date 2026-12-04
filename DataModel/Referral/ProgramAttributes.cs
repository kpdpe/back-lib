using Newtonsoft.Json;

namespace ScanPay.DataModel.Model
{
    public class ProgramAttributes
    {
        // discounts
        public int ReferrerPercentDiscount { get; set; } = 0;

        public decimal ReferrerFixedAmountDiscount { get; set; } = 0;

        public int RefereePercentDiscount { get; set; } = 0;

        public decimal RefereeFixedAmountDiscount { get; set; } = 0;

        // payout config (referrer)
        public string ReferrerPayoutCycle { get; set; } = "monthly";

        public long ReferrerPayoutFrequency { get; set; } = 1;

        public string RefereePayoutCycle { get; set; } = "monthly";


        public long RefereePayoutFrequency { get; set; } = 0;

        // commission - percent_platform_fee / fixed_platform_fee
        public string ReferrerCommissionType { get; set; } = "percent_platform_fee";

        // if percent type, value = 20 -> 20%, fixed: value = .10 -> 10 cents per donation. 
        public decimal ReferrerCommissionValue { get; set; } = 0m;

        public int ReferrerHoldDays { get; set; } = 30;
    }
}