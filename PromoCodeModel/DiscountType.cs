using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.PromoCode.Model
{
    public class DiscountType
    {
        public enum Type
        {
            NA = -1,
            FixedAmount = 0,
            PercentOff = 1
        }

        public static Type StringToType(string type)
        {
            Type discountType = Type.NA;

            string lowerCase = FormatValue.Replace(type.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "percent_off": discountType = Type.PercentOff; break;
                case "fixed_amount": discountType = Type.FixedAmount; break;
                default: discountType = Type.NA; break;
            }

            return discountType;
        }

        public static string TypeToString(DiscountType.Type discountType)
        {
            string typeString = "na";

            switch (discountType)
            {
                case Type.PercentOff: typeString = "percent_off"; break;
                case Type.FixedAmount: typeString = "fixed_amount"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }
    }
}
