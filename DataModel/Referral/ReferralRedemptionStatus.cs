using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public static class ReferralRedemptionStatus
    {
        public const string Requested = "requested";
        public const string Processing = "processing";
        public const string Paid = "paid";
        public const string Failed = "failed";
        public const string Canceled = "canceled";
        public const string Approved = "approved";
    }
}
