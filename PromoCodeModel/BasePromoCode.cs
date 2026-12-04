using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ScanPay.PromoCode.Model;


namespace ScanPay.PromoCode.Model
{
    public class BasePromoCode : BaseLambdaClass
    {
        private DataModel.Model.PromoCode _promoCode = null;

        protected string _code = "";
        protected string _accountID = "";
        protected PromoCodeAttributes _attributes = null;
        
        // force explicit creation 
        protected BasePromoCode() { }

        protected BasePromoCode(PromoCodeAttributes attributes, ILambdaContext context)
            : base(context)
        {
            _attributes = attributes;
        }

        protected BasePromoCode(string accountID, string code, ILambdaContext context)
            : base(context)
        {
            _accountID = accountID;
            _code = code;
        }

        protected async Task<DataModel.Model.PromoCode> GetPromoCodeAsync() 
        {
            if (FormatValue.IsNull(_promoCode)) 
            {
                List<DataModel.Model.PromoCode> promoCodes = await PromoCodeOperation.GetPromoCodesAsync(_accountID, _context);
                if (FormatValue.NotNull(promoCodes))
                {
                    _promoCode = promoCodes.Find(item => FormatValue.IsEqual(item.Code, _code));
                }
            }

            return _promoCode;
        }
    }
}
