using ScanPay.DataModel.Model;
using System;

namespace ScanPay.Referral.Model
{
    public static class ReferralCommissionCalculator
    {
        public static decimal CalculateAmount(
            string commissionType,
            decimal commissionValue,
            decimal grossAmount,
            decimal platformFeeAmount)
        {
            if (commissionValue <= 0)
                return 0m;

            decimal amount = 0m;

            switch ((commissionType ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "percent_platform_fee":
                    amount = platformFeeAmount * (commissionValue / 100m);
                    break;

#if false
                case "percent_gross":
                    amount = grossAmount * (commissionValue / 100m);
                    break;
#endif

                case "fixed_amount":
                    amount = commissionValue;
                    break;

                default:
                    amount = 0m;
                    break;
            }

            if (amount < 0)
                amount = 0m;

            return Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        }

        public static decimal CalculateSubscriptionAmount(
            string commissionType,
            decimal commissionValue,
            decimal subscriptionAmount,
            RecurringFrequency.Frequency subscriptionFrequency)
        {
            if (commissionValue <= 0)
                return 0m;

            decimal amount = 0m;

            switch ((commissionType ?? string.Empty).Trim().ToLowerInvariant())
            {

                default:
                    amount = 0m;
                    break;
            }

            if (amount < 0)
                amount = 0m;

            return Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        }
    }
}