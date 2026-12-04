using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Referral.Model
{
    public class ReferralCommissionReservationResult
    {
        public decimal Amount { get; set; }

        public int Count { get; set; }

        public List<string> CommissionIDs { get; set; } =
            new List<string>();
    }
}
