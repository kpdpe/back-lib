using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class TemplateName
    {
        public enum Type
        {
            NA = -1,
            Welcome = 0,
            FundSettled = 1
        }

        public static Type StringToType(string type)
        {
            Type templateType = Type.NA;

            string lowerCase = FormatValue.Replace(type.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "na": templateType = Type.NA; break;
                case "welcome": templateType = Type.Welcome; break;
                case "fund_settled": templateType = Type.FundSettled; break;
                default: templateType = Type.NA; break;
            }

            return templateType;
        }

        public static string TypeToString(Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.NA: typeString = "na"; break;
                case Type.Welcome: typeString = "welcome"; break;
                case Type.FundSettled: typeString = "fund_settled"; break;
                default: type = Type.NA; break;
            }

            return typeString;
        }

        public static string TypeToFriendlyString(Type type)
        {
            string typeString = "NA";

            switch (type)
            {
                case Type.NA: typeString = "NA"; break;
                case Type.Welcome: typeString = "Welcome"; break;
                case Type.FundSettled: typeString = "Fund Settled"; break;
                default: type = Type.NA; break;
            }

            return typeString;
        }
    }
}
