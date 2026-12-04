using System;
using ScanPay.DataModel.Model;

namespace ScanPay.Referral.Model
{
    public static class ReferralCommissionIntegrity
    {
        public static void Validate(ReferralCommissionDb commission, string codeOwnerAccountID)
        {
            if (commission == null) throw new ArgumentNullException(nameof(commission));
            if (string.IsNullOrWhiteSpace(commission.ReferrerAccountID) ||
                string.IsNullOrWhiteSpace(commission.RefereeAccountID))
                throw new InvalidOperationException("Referrer and referee account IDs are required.");
            if (string.Equals(commission.ReferrerAccountID.Trim(), commission.RefereeAccountID.Trim(), StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("An organization cannot refer itself.");
            if (string.IsNullOrWhiteSpace(codeOwnerAccountID) ||
                !string.Equals(commission.ReferrerAccountID, codeOwnerAccountID, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("ReferrerAccountID must be the owner of the referral code.");
            // Do not reassign an award computed under another account's program.
            commission.ReferrerAccountID = codeOwnerAccountID;
            if ((string.Equals(commission.CommissionType, ReferralCommissionType.Subscription, StringComparison.OrdinalIgnoreCase) || string.Equals(commission.SourceTransactionType, ReferralCommissionType.Subscription, StringComparison.OrdinalIgnoreCase)) &&
                (!string.Equals(commission.CommissionType, ReferralCommissionType.Subscription, StringComparison.Ordinal) || !string.Equals(commission.SourceTransactionType, ReferralCommissionType.Subscription, StringComparison.Ordinal)))
                throw new InvalidOperationException("Subscription commissions require subscription in both type fields.");
        }
    }
}