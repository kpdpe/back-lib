using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public static class ReferralPayoutMethod
    {
        public const string Ach = "ach";
        public const string Stripe = "stripe";
        public const string PayPal = "paypal";
        public const string Wallet = "wallet";
        public const string Manual = "manual";
    }
}
