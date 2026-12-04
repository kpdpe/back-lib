using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Threading.Tasks;

namespace ScanPay.Referral.Model
{
    public static class ReferralEligibilityDataProvider
    {
        public static async Task<ReferralPayoutEligibilityContext> BuildAsync(
            ReferralCommissionDb commission,
            ReferralPayoutPolicyDb policy,
            ILambdaContext context)
        {
            if (commission == null)
                return null;

            bool referrerActive = true;
            bool refereeActive = true;
            bool verifiedNonprofit = true;

            // For transaction-based commissions, the commission itself proves the
            // qualifying transaction exists.
            int donationCount = 1;

            decimal totalRaisedAmount =
                commission.GrossAmount > 0
                    ? commission.GrossAmount
                    : commission.PlatformFeeAmount;

            bool hasOpenDisputes = false;

            DateTime? activationDate = null;
            if (ReferralPayoutEligibilityService.IsRollingWindow(policy) && (policy.RequireWithinPayoutWindow ?? true))
            {
                var attribution = await DbCRUD<ReferralAttributionDb>.ReadAsync(commission.RefereeAccountID, context);
                if (attribution != null && attribution.ReferrerID == commission.ReferrerAccountID &&
                    attribution.ProgramID == commission.ProgramID)
                {
                    // Pre-field records retain their original start, never today's date.
                    activationDate = attribution.ReferralActivatedDateEpochMs > 0
                        ? DateTimeOffset.FromUnixTimeMilliseconds(attribution.ReferralActivatedDateEpochMs).UtcDateTime
                        : attribution.CreateDate;
                }
            }


            return new ReferralPayoutEligibilityContext
            {
                ReferrerAccountID = commission.ReferrerAccountID,
                RefereeAccountID = commission.RefereeAccountID,

                ReferrerAccountActive = referrerActive,
                RefereeAccountActive = refereeActive,
                RefereeIsVerifiedNonprofit = verifiedNonprofit,

                DonationCount = donationCount,
                TotalRaisedAmount = totalRaisedAmount,

                PendingPayoutAmount = commission.CommissionAmount,
                HasOpenDisputes = hasOpenDisputes,

                DonationDateUtc = commission.EarnedDate,
                CommissionEarnedDateUtc = commission.EarnedDate,
                ReferralActivationDateUtc = activationDate,

                // Important: use the stored AvailableDate, not DateTime.UtcNow.AddDays(...)
                HoldUntilUtc = commission.AvailableDate
            };
        }
    }
}
