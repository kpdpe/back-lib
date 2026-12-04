using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Referral.Model
{
    public class SubscriptionCommissionCalculation
    {
        public decimal MonthlySubscriptionValue { get; set; }
        public long CommissionableMonths { get; set; }
        public decimal CommissionBaseAmount { get; set; }
        public decimal CommissionAmount { get; set; }
        public long NewReferrerPayoutCount { get; set; }
    }
}
