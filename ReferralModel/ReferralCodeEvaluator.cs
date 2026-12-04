using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Threading.Tasks;

namespace ScanPay.Referral.Model
{
    public class ReferralCodeEvaluator: BaseReferralCode
    {
        public ReferralCodeEvaluator(string accountID, string referralCode, ILambdaContext context)
            : base(accountID, referralCode, context) { }

        /// <summary>
        /// Checks if the referral code is valid.
        /// </summary>
        public async Task<bool> IsValidCodeAsync()
        {
            return await IsValidReferralCodeAsync();
        }

        /// <summary>
        /// Computes the referral fee based on the program attributes and subscription fee.
        /// </summary>
        public async Task<Decimal> ComputeReferralFeeAsync(decimal subscriptionFee)
        {
            ProgramAttributes attributes = await GetReferralProgramAttributesAsync();
            if (FormatValue.NotNull(attributes))
            {
                if (attributes.RefereePercentDiscount > 0)
                {
                    return (attributes.RefereePercentDiscount / 100) * subscriptionFee;
                }
                else if (attributes.RefereeFixedAmountDiscount > 0)
                {
                    return attributes.ReferrerFixedAmountDiscount;
                }
            }
            return 0;
        }
    }
}
