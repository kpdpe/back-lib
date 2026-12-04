using System;
using ScanPay.DataModel.Model;
using ScanPay.Referral.Model;

int checks = 0;
void Check(bool condition, string name)
{
    if (!condition) throw new Exception(name);
    checks++;
}
var start = new DateTime(2020, 2, 29, 0, 0, 0, DateTimeKind.Utc);
var policy = new ReferralPayoutPolicyDb
{
    PayoutWindowDays = 365, RequireWithinPayoutWindow = true,
    RequireVerifiedNonprofit = false, RequireFirstDonation = false,
    MinimumDonationCount = 0, RequireHoldPeriodComplete = false,
    MinimumPayoutAmount = 50
};
var context = new ReferralPayoutEligibilityContext
{
    ReferrerAccountID = "referrer", RefereeAccountID = "referee",
    ReferralActivationDateUtc = start, PendingPayoutAmount = 100
};
foreach (var basis in new[] { "referral_start_date", "referral_activation_date", "REFERRAL_ACTIVATION_DATE" })
{
    policy.PayoutWindowBasis = basis;
    foreach (var sample in new[] { (-1L, false), (0L, true), (365L * 86400000 - 1, true), (365L * 86400000, false), (366L * 86400000, false) })
    {
        context.CommissionEarnedDateUtc = start.AddMilliseconds(sample.Item1);
        Check((ReferralPayoutEligibilityService.EvaluateEarningWindow(policy, context) == null) == sample.Item2, basis + " boundary " + sample.Item1);
    }
    context.CommissionEarnedDateUtc = start.AddDays(364);
    Check(ReferralPayoutEligibilityService.Evaluate(policy, context).IsEligible, "Release years after valid earning");
    context.CommissionEarnedDateUtc = DateTime.UtcNow;
    context.ReferralActivationDateUtc = null;
    Check(ReferralPayoutEligibilityService.EvaluateEarningWindow(policy, context) != null, "Missing activation fails closed");
    Check(ReferralPayoutEligibilityService.Evaluate(policy, context, ReferralPayoutEligibilityMode.Collection).IsEligible, "Aggregate collection after expiry");
    context.PendingPayoutAmount = 49;
    Check(!ReferralPayoutEligibilityService.Evaluate(policy, context, ReferralPayoutEligibilityMode.Collection).IsEligible, "Collection minimum preserved");
    context.PendingPayoutAmount = 100;
    context.ReferralActivationDateUtc = start;
}
policy.RequireWithinPayoutWindow = false;
Check(ReferralPayoutEligibilityService.EvaluateEarningWindow(policy, context) == null, "Disabled window");
policy.RequireWithinPayoutWindow = true;
policy.PayoutWindowDays = 0;
Check(ReferralPayoutEligibilityService.EvaluateEarningWindow(policy, context) == null, "Legacy unbounded policy");
policy.PayoutWindowBasis = "commission_earned_date";
policy.PayoutEndEpochMs = new DateTimeOffset(start).ToUnixTimeMilliseconds();
context.CommissionEarnedDateUtc = start;
Check(ReferralPayoutEligibilityService.EvaluateEarningWindow(policy, context) == null, "Legacy fixed end inclusive");
context.CommissionEarnedDateUtc = start.AddMilliseconds(1);
Check(ReferralPayoutEligibilityService.EvaluateEarningWindow(policy, context) != null, "Legacy fixed expiry");
policy.PayoutWindowDays = 365;
policy.PayoutWindowBasis = "referral_activation_date";
context.CommissionEarnedDateUtc = start.AddDays(1);
Check(ReferralPayoutEligibilityService.EvaluateEarningWindow(policy, context) != null, "Rolling fixed cap uses earned date");
policy.PayoutEndEpochMs = null;
policy.PayoutStartEpochMs = new DateTimeOffset(start.AddDays(2)).ToUnixTimeMilliseconds();
Check(ReferralPayoutEligibilityService.EvaluateEarningWindow(policy, context) != null, "Rolling fixed start uses earned date");
policy.PayoutStartEpochMs = null;
context.HoldUntilUtc = DateTime.UtcNow.AddDays(1);
policy.RequireHoldPeriodComplete = true;
Check(!ReferralPayoutEligibilityService.Evaluate(policy, context).IsEligible, "Hold still blocks release");
Check(ReferralPayoutEligibilityService.EvaluateEarningWindow(policy, context) == null, "Hold does not block accrual");
context.HoldUntilUtc = DateTime.UtcNow.AddDays(-1);
Check(ReferralPayoutEligibilityService.Evaluate(policy, context).IsEligible, "Completed hold releases valid earnings");
policy.PayoutWindowDays = -1;
Check(ReferralPayoutEligibilityService.EvaluateEarningWindow(policy, context) != null, "Negative duration rejected");
Console.WriteLine($"Passed {checks} referral window checks.");
