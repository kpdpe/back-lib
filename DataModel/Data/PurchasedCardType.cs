using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class PurchasedCardType
    {
        public enum Type
        {
            NA=-1,
            GiftCard=0,
            ReloadableCard=1
        }

        public static Type StringToType(string typeString)
        {
            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower(), ' ', '_');
            switch (lowerCase)
            {
                case "na": type = Type.NA; break;
                case "gift_card": type = Type.GiftCard; break;
                case "reloadable_card": type = Type.ReloadableCard; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(PurchasedCardType.Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.NA: typeString = "na"; break;
                case Type.GiftCard: typeString = "gift_card"; break;
                case Type.ReloadableCard: typeString = "reloadable_card"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }

        public static string TypeToFriendlyString(PurchasedCardType.Type type)
        {
            string typeString = "NA";

            switch (type)
            {
                case Type.NA: typeString = "NA"; break;
                case Type.GiftCard: typeString = "Gift Card"; break;
                case Type.ReloadableCard: typeString = "Reloadable Card"; break;
                default: typeString = "NA"; break;
            }

            return typeString;
        }
    }
}
