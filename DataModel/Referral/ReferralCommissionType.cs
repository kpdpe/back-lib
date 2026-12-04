using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public static class ReferralCommissionType
    {
        public const string Subscription = "subscription";
        public const string PlatformFee = "platform-fee";
        public const string Bonus = "bonus";
        public const string Adjustment = "adjustment";
    }
    
    public static class ReferralCommissionCalculationType
    {
        public const string PercentPlatformFee = "percent_platform_fee";
        public const string PercentGross = "percent_gross";
        public const string FixedAmount = "fixed_amount";
    }
}
