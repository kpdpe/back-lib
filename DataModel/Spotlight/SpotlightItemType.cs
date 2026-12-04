using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class SpotlightItemType
    {
        public enum Type
        {
            NA = -1,
            Headline = 0,
            Cause = 1,
            Organization = 2
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "headline": type = Type.Headline; break;
                case "cause": type = Type.Cause; break;
                case "organization": type = Type.Organization; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.Headline: typeString = "headline"; break;
                case Type.Cause: typeString = "cause"; break;
                case Type.Organization: typeString = "organization"; break;
                default: type = Type.NA; break;
            }

            return typeString;
        }
    }
}
