using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class MerchantType
    {
        public enum Type
        {
            NA = -1,
            RETAIL = 1,
            RESTAURANT = 2,
            ENTERTAINMENT = 3,
            MASSAGE = 4,
            HAIR_DRESSER = 5,
            NAIL_SALON = 6,
            CANNABIS = 7,
            NONPROFIT = 8,
            FORPROFIT = 9
        }

        public static List<string> AvailableMerchantTypes()
        {
            return new List<string>()
            {
                "Retail",
                "Restaurant",
                "Entertainment",
                "Massage",
                "Hair Dresser",
                "Nail Salon",
                "Cannabis",
                "Non Profit",
                "For Profit"
            };
        }

        public static Type StringToType(string type)
        {
            Type merchantType = Type.NA;

            string lowerCase = FormatValue.Replace(type.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "retail": merchantType = Type.RETAIL; break;
                case "restaurant": merchantType = Type.RESTAURANT; break;
                case "entertainment": merchantType = Type.ENTERTAINMENT; break;
                case "massage": merchantType = Type.MASSAGE; break;
                case "hair_dresser": merchantType = Type.HAIR_DRESSER; break;
                case "nail_salon": merchantType = Type.NAIL_SALON; break;
                case "cannabis": merchantType = Type.CANNABIS; break;
                case "non_profit": merchantType = Type.NONPROFIT; break;
                case "for_profit": merchantType = Type.FORPROFIT; break;
                default: merchantType = Type.NA; break;
            }

            return merchantType;
        }

        public static string TypeToString(MerchantType.Type merchantType)
        {
            string typeString = "na";

            switch (merchantType)
            {
                case Type.RETAIL: typeString = "retail"; break;
                case Type.RESTAURANT: typeString = "restaurant"; break;
                case Type.ENTERTAINMENT: typeString = "entertainment"; break;
                case Type.MASSAGE: typeString = "massage"; break;
                case Type.HAIR_DRESSER: typeString = "hair_dresser"; break;
                case Type.NAIL_SALON: typeString = "nail_salon"; break;
                case Type.CANNABIS: typeString = "cannabis"; break;
                case Type.NONPROFIT: typeString = "non_profit"; break;
                case Type.FORPROFIT: typeString = "for_profit"; break;
                default: merchantType = Type.NA; break;
            }

            return typeString;
        }

        public static string TypeToFriendlyString(MerchantType.Type merchantType)
        {
            string typeString = "NA";

            switch (merchantType)
            {
                case Type.RETAIL: typeString = "Retail"; break;
                case Type.RESTAURANT: typeString = "Restaurant"; break;
                case Type.ENTERTAINMENT: typeString = "Entertainment"; break;
                case Type.MASSAGE: typeString = "Massage"; break;
                case Type.HAIR_DRESSER: typeString = "Hair Dresser"; break;
                case Type.NAIL_SALON: typeString = "Nail Salon"; break;
                case Type.CANNABIS: typeString = "Cannabis"; break;
                case Type.NONPROFIT: typeString = "Non Profit"; break;
                case Type.FORPROFIT: typeString = "For Profit"; break;
                default: merchantType = Type.NA; break;
            }

            return typeString;
        }
    }
}
