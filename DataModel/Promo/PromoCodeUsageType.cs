using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class PromoCodeUsageType
    {
        public enum Type
        {
            NA = -1,
            SingleUse = 0,          // one use only
            MultipleUse = 1,        // unlimited uses
            MultipleUseLimit = 2,   // up to a number of uses -- first 100 
            TimeBox = 3,            // expired outside time box 
            UsageCredit = 4         // punch card scenario: i.e. 10 punches = 1 free item
        }

        public static Type StringToType(string typeString)
        {
            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "single_use": type = Type.SingleUse; break;
                case "multiple_use": type = Type.MultipleUse; break;
                case "multiple_use_limit": type = Type.MultipleUseLimit; break;
                case "time_box": type = Type.MultipleUseLimit; break;
                case "usage_credit": type = Type.UsageCredit; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.SingleUse: typeString = "single_use"; break;
                case Type.MultipleUse: typeString = "multiple_use"; break;
                case Type.MultipleUseLimit: typeString = "multiple_use_limit"; break;
                case Type.TimeBox: typeString = "time_box"; break;
                case Type.UsageCredit: typeString = "usage_credit"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }
    }
}
