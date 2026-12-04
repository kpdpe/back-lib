using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class LoyaltyOfferType
    {
        public enum Type
        {
            NA=-1,
            Percent=0,
            Dollar=1,
            Quantity=2,
            PunchCard=3
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower(), ' ', '_');
            switch (lowerCase)
            {
                case "na": type = Type.NA; break;
                case "percent": type = Type.Percent; break;
                case "dollar": type = Type.Dollar; break;
                case "quantity": type = Type.Quantity; break;
                case "punch_card": type = Type.Quantity; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(LoyaltyOfferType.Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.NA: typeString = "na"; break;
                case Type.Percent: typeString = "percent"; break;
                case Type.Dollar: typeString = "dollar"; break;
                case Type.Quantity: typeString = "quantity"; break;
                case Type.PunchCard: typeString = "punch_card"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }

        public static string TypeToFriendlyString(LoyaltyOfferType.Type type)
        {
            string typeString = "NA";

            switch (type)
            {
                case Type.NA: typeString = "NA"; break;
                case Type.Percent: typeString = "Percent"; break;
                case Type.Dollar: typeString = "Dollar"; break;
                case Type.Quantity: typeString = "Quantity"; break;
                case Type.PunchCard: typeString = "Punch Card"; break;
                default: typeString = "NA"; break;
            }

            return typeString;
        }

        public static List<string> AvailableDiscountTypes()
        {
            return new List<string>()
            {
                { "Percent" },
                { "Dollar" },
                { "Quantity" },
                { "Punch Card" }
            };
        }
    }
}
