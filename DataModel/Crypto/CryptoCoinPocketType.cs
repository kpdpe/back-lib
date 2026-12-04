using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class CryptoCoinPocketType
    {
        public enum Type
        {
            NA = -1,
            Account = 0,
            Platform = 1
        }

        public static Type StringToType(string typeString)
        {
            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower(), ' ', '_');
            switch (lowerCase)
            {
                case "account": type = Type.Account; break;
                case "platform": type = Type.Platform; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(CryptoCoinPocketType.Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.Account: typeString = "account"; break;
                case Type.Platform: typeString = "platform"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }
    }
}
