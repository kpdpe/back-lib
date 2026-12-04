using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public static class ReferralCommissionStatus
    {
        public const string Pending = "pending";
        public const string Available = "available";
        public const string Redeemed = "redeemed";
        public const string Paid = "paid";
        public const string Reversed = "reversed";
        public const string Cancelled = "cancelled";
        public const string Payable = "payable";
        public const string Eligible = "eligible";
        public const string Approved = "approved";

    }
}
