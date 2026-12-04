using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Referral.Model
{
    public static class ReferralPayoutEligibilityMode
    {
        public const string Release = "release";
        public const string Collection = "collection";
    }

    public static class ReferralPayoutEligibilityService
    {
        public static ReferralPayoutEligibilityResult Evaluate(
            ReferralPayoutPolicyDb policy,
            ReferralPayoutEligibilityContext context,
            string evaluationMode = ReferralPayoutEligibilityMode.Release)
        {
            var result = new ReferralPayoutEligibilityResult();

            if (policy == null)
            {
                result.FailedRules.Add("Referral payout policy is required.");
                result.IsEligible = false;
                return result;
            }

            if (context == null)
            {
                result.FailedRules.Add("Referral payout eligibility context is required.");
                result.IsEligible = false;
                return result;
            }

            void Pass(string message)
            {
                result.PassedRules.Add(message);
            }

            void Fail(string message)
            {
                result.FailedRules.Add(message);
            }

            bool isCollection =
                string.Equals(
                    evaluationMode,
                    ReferralPayoutEligibilityMode.Collection,
                    StringComparison.OrdinalIgnoreCase);

            if ((policy.BlockSelfReferral ?? true) &&
                string.Equals(
                    context.ReferrerAccountID,
                    context.RefereeAccountID,
                    StringComparison.OrdinalIgnoreCase))
            {
                Fail("Self-referrals are not allowed.");
            }
            else
            {
                Pass("Self-referral check passed.");
            }

            if ((policy.RequireReferrerAccountActive ?? true) &&
                !context.ReferrerAccountActive)
            {
                Fail("Referrer account is inactive.");
            }
            else
            {
                Pass("Referrer account active.");
            }

            if ((policy.RequireRefereeAccountActive ?? true) &&
                !context.RefereeAccountActive)
            {
                Fail("Referee account is inactive.");
            }
            else
            {
                Pass("Referee account active.");
            }

            if ((policy.RequireVerifiedNonprofit ?? true) &&
                !context.RefereeIsVerifiedNonprofit)
            {
                Fail("Referred nonprofit must be verified.");
            }
            else
            {
                Pass("Nonprofit verification passed.");
            }

            if ((policy.RequireFirstDonation ?? true) &&
                context.DonationCount < 1)
            {
                Fail("At least one donation is required.");
            }
            else
            {
                Pass("First donation requirement passed.");
            }

            if (context.TotalRaisedAmount < policy.MinimumRaisedAmount)
            {
                Fail($"Minimum raised amount of {policy.MinimumRaisedAmount:C} not met.");
            }
            else
            {
                Pass("Minimum raised amount requirement passed.");
            }

            if (context.DonationCount < policy.MinimumDonationCount)
            {
                Fail($"Minimum donation count of {policy.MinimumDonationCount} not met.");
            }
            else
            {
                Pass("Minimum donation count requirement passed.");
            }

            if ((policy.RequireNoOpenDisputes ?? true) &&
                context.HasOpenDisputes)
            {
                Fail("Open disputes exist.");
            }
            else
            {
                Pass("Dispute check passed.");
            }

            if ((policy.RequireHoldPeriodComplete ?? true) &&
                context.HoldUntilUtc.HasValue &&
                DateTime.UtcNow < context.HoldUntilUtc.Value)
            {
                Fail($"Hold period active until {context.HoldUntilUtc.Value:u}");
            }
            else
            {
                Pass("Hold period complete.");
            }

            // Rolling windows are enforced before accrual; collection aggregates
            // already-earned commissions and must not use today's date.
            if (!(isCollection && IsRollingWindow(policy)))
            {
                string windowFailure = EvaluateEarningWindow(policy, context);
                if (windowFailure != null) Fail(windowFailure);
                else Pass("Payout window requirement passed.");
            }

            // IMPORTANT:
            // Minimum payout threshold should only block manual collection,
            // not Pending -> Available release.
            if (isCollection)
            {
                if (context.PendingPayoutAmount < policy.MinimumPayoutAmount)
                {
                    Fail($"Minimum payout amount of {policy.MinimumPayoutAmount:C} not met.");
                }
                else
                {
                    Pass("Minimum payout amount passed.");
                }
            }
            else
            {
                Pass("Minimum payout amount check skipped for commission release.");
            }

            result.IsEligible = result.FailedRules.Count == 0;

            return result;
        }

        public static bool IsRollingWindow(ReferralPayoutPolicyDb policy) =>
            policy != null && policy.PayoutWindowDays != 0 &&
            (string.Equals(policy.PayoutWindowBasis, "referral_start_date", StringComparison.OrdinalIgnoreCase) ||
             string.Equals(policy.PayoutWindowBasis, "referral_activation_date", StringComparison.OrdinalIgnoreCase));

        // Null means the earning window permits accrual. Other eligibility rules
        // (hold, verification, minimum payout) remain release/collection concerns.
        public static string EvaluateEarningWindow(
            ReferralPayoutPolicyDb policy, ReferralPayoutEligibilityContext context)
        {
            if (policy == null || !(policy.RequireWithinPayoutWindow ?? true)) return null;
            bool rolling = IsRollingWindow(policy);
            DateTime earned = context.CommissionEarnedDateUtc;
            if (rolling)
            {
                if (policy.PayoutWindowDays < 0) return "Invalid referral earning duration.";
                if (!context.ReferralActivationDateUtc.HasValue || context.ReferralActivationDateUtc.Value == default)
                    return "Referral activation date is required for the earning window.";
                DateTime start = context.ReferralActivationDateUtc.Value;
                if (earned < start) return "Commission is before referral activation.";
                // End is exclusive: exactly 365 elapsed days for a one-year policy.
                if ((earned - start).TotalDays >= policy.PayoutWindowDays)
                    return "Commission is after the referral earning window.";
            }
            DateTime basisDate = rolling ? earned : ResolveWindowBasisDate(policy, context);
            if (policy.PayoutStartEpochMs.HasValue && basisDate < DateTimeOffset.FromUnixTimeMilliseconds(policy.PayoutStartEpochMs.Value).UtcDateTime)
                return "Commission is before payout window start.";
            if (policy.PayoutEndEpochMs.HasValue && basisDate > DateTimeOffset.FromUnixTimeMilliseconds(policy.PayoutEndEpochMs.Value).UtcDateTime)
                return "Commission is after payout window end.";
            return null;
        }

        private static DateTime ResolveWindowBasisDate(
            ReferralPayoutPolicyDb policy,
            ReferralPayoutEligibilityContext context)
        {
            string basis =
                policy.PayoutWindowBasis ?? "commission_earned_date";

            switch (basis.ToLowerInvariant())
            {
                case "donation_date":
                    return context.DonationDateUtc;

                case "referral_activation_date":
                    return context.ReferralActivationDateUtc
                        ?? context.CommissionEarnedDateUtc;

                case "commission_earned_date":
                default:
                    return context.CommissionEarnedDateUtc;
            }
        }

        public static async Task<ReferralPayoutEligibilityResult> EvaluateCollectionEligibilityAsync(
            string referrerAccountID,
            ReferralPayoutPolicyDb policy,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(referrerAccountID))
                throw ResponseStatusFactory.BadRequest("ReferrerAccountID is required.");

            if (policy == null)
                throw ResponseStatusFactory.BadRequest("Referral payout policy is required.");

            decimal availableToCollect =
                await ReferralCommissionService.GetAvailableToCollectAmountAsync(
                    referrerAccountID,
                    context);

            var eligibilityContext = new ReferralPayoutEligibilityContext
            {
                ReferrerAccountID = referrerAccountID,

                ReferrerAccountActive = true,
                RefereeAccountActive = true,
                RefereeIsVerifiedNonprofit = true,

                DonationCount = 1,
                TotalRaisedAmount = availableToCollect,
                PendingPayoutAmount = availableToCollect,

                HasOpenDisputes = false,

                CommissionEarnedDateUtc = DateTime.UtcNow,
                DonationDateUtc = DateTime.UtcNow,
                ReferralActivationDateUtc = DateTime.UtcNow,
                HoldUntilUtc = null
            };

            return Evaluate(
                policy,
                eligibilityContext,
                ReferralPayoutEligibilityMode.Collection);
        }
    }
}
