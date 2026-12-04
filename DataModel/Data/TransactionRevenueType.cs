using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class TransactionRevenueType
    {
        public enum Type
        {
            NA = -1,
            None = 0,
            Tipping = 1,
            PayerCover = 2
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "na": type = Type.NA; break;
                case "none": type = Type.None; break;
                case "tipping": type = Type.Tipping; break;
                case "payer_cover": type = Type.PayerCover; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(TransactionRevenueType.Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.NA: typeString = "na"; break;
                case Type.None: typeString = "none"; break;
                case Type.Tipping: typeString = "tipping"; break;
                case Type.PayerCover: typeString = "payer_cover"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }
    }
}
