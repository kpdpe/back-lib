using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ScanPay.Referral.Model
{
    public class BaseReferralCode : BaseLambdaClass
    {
        private ScanPay.DataModel.Model.Referral _referral = null;

        protected string _referralCode = DefaultValue.EMPTY_STRING;
        protected string _accountID = DefaultValue.EMPTY_STRING;
        protected ProgramAttributes _attributes = null;

        protected BaseReferralCode() { }

        protected BaseReferralCode(string accountID, string referralCode, ILambdaContext context)
            : base(context)
        {
            _accountID = accountID;
            _referralCode = referralCode;
        }

        protected async Task<ScanPay.DataModel.Model.Referral> GetReferralAsync()
        {
            if (FormatValue.IsNull(_referral))
            {
                List<ScanPay.DataModel.Model.Referral> referrals = await ReferralOperation.GetReferralsAsync(_accountID, _context);
                if (FormatValue.NotNull(referrals))
                {
                    _referral = referrals.Find(item => FormatValue.IsEqual(item.ReferralCode, _referralCode));
                }
            }
            return _referral;
        }

        protected async Task<bool> IsValidReferralCodeAsync()
        {
            ScanPay.DataModel.Model.Referral referral = await GetReferralAsync();
            return referral != null && referral.RefereeID != DefaultValue.EMPTY_STRING;
        }

        protected async Task<ProgramAttributes> GetReferralProgramAttributesAsync()
        {
            if (_attributes == null)
            {
                ScanPay.DataModel.Model.Referral referral = await GetReferralAsync();
                if (FormatValue.NotNull(referral))
                {
                    ReferralProgram referralProgram = await ReferralOperation.GetReferralProgramAsync(referral.ProgramID, _context);
                    if (FormatValue.NotNull(referralProgram))
                    {
                        _attributes = referralProgram.CodeAttributes;
                    }
                }
            }
            return _attributes;
        }
    }
}