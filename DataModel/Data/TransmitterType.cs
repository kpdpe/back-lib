using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class TransmitterType
    {
        public enum Type
        {
            NA=-1,
            Stripe=0,
            MasterCard=1
        }

        public static Type StringToType(string typeString)
        {
            Type type = Type.NA;

            // convert to lowercase and replace empty space to underscore to handle friendly name 
            string lowerCase = FormatValue.Replace(typeString.ToLower(), ' ', '_');
            switch (lowerCase)
            {
                case "stripe": type = Type.Stripe; break;
                case "mastercard_send": type = Type.MasterCard; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(TransmitterType.Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.Stripe: typeString = "stripe"; break;
                case Type.MasterCard: typeString = "mastercard_send"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }

        public static string TypeToFriendlyString(TransmitterType.Type type)
        {
            string typeString = "NA";

            switch (type)
            {
                case Type.Stripe: typeString = "Stripe"; break;
                case Type.MasterCard: typeString = "Mastercard Send"; break;
                default: typeString = "NA"; break;
            }

            return typeString;
        }
    }
}
