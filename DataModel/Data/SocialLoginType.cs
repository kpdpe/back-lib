using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class SocialLoginType
    {
        public enum Type
        {
            NA=-1,
            Facebook=0,
            Google=1
        }

        public static Type StringToType(string typeString)
        {
            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "na": type = Type.NA; break;
                case "facebook": type = Type.Facebook; break;
                case "google": type = Type.Google; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(SocialLoginType.Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.NA: typeString = "na"; break;
                case Type.Facebook: typeString = "facebook"; break;
                case Type.Google: typeString = "google"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }

        public static string TypeToFriendlyString(SocialLoginType.Type type)
        {
            string typeString = "NA";

            switch (type)
            {
                case Type.NA: typeString = "NA"; break;
                case Type.Facebook: typeString = "Facebook"; break;
                case Type.Google: typeString = "Google"; break;
                default: typeString = "NA"; break;
            }

            return typeString;
        }
    }
}
