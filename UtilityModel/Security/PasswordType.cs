using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model
{
    public class PasswordType
    {
        public enum Type
        {
            NA,
            SocialLogin,
            CoinPocket
        }

        public static Type StringToType(string type)
        {
            Type passwordType = Type.NA;

            switch (type)
            {
                case "social_login": passwordType = Type.SocialLogin; break;
                case "coin_pocket": passwordType = Type.CoinPocket; break;
                default: passwordType = Type.NA; break;
            }

            return passwordType;
        }

        public static string TypeToString(PasswordType.Type passwordType)
        {
            string typeString = "na";

            switch (passwordType)
            {
                case Type.SocialLogin: typeString = "social_login"; break;
                case Type.CoinPocket: typeString = "coin_pocket"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }
    }
}
