using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class CryptoCoinType
    {
        public enum Type
        {
            NA=-1,
            Bitcoin=2
        }

        public static Type StringToType(string typeString)
        {
            Type type = Type.NA;

            // convert to lowercase and replace empty space to underscore to handle friendly name 
            string lowerCase = FormatValue.Replace(typeString.ToLower(), ' ', '_');
            switch (lowerCase)
            {
                case "na": type = Type.NA; break;
                case "btc": type = Type.Bitcoin; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(CryptoCoinType.Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.Bitcoin: typeString = "btc"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }


        public static string TypeToSymbol(CryptoCoinType.Type type)
        {
            string symbolString = "";

            switch (type)
            {
                case Type.Bitcoin: symbolString = "btc"; break;
                default: symbolString = "na"; break;
            }

            return symbolString;
        }

        public static string TypeToFriendlyString(CryptoCoinType.Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.Bitcoin: typeString = "BTC"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }
    }
}
