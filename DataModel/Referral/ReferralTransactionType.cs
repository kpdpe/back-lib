using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public static class ReferralTransactionType
    {
        public const string ReferralCommissionAccrual = "referral_commission_accrual";
        public const string ReferralCommissionRedemption = "referral_commission_redemption";
        public const string ReferralCommissionPayout = "referral_commission_payout";
        public const string ReferralCommissionReversal = "referral_commission_reversal";
        public const string ReferralCommissionAdjustment = "referral_commission_adjustment";
    }
}
