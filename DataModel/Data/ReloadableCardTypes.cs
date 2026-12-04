using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class PlatformCard
    {
        public readonly string CashPocketCardID = "8d4b7265-e027-474d-971e-12a7492529cb";
        public readonly string CannabisCardID = "8bc8bd68-b98c-4115-aac4-09065a10fe75";
    }

    public class ReloadableCardTypes
    {
        public enum Type
        {
            NA=-1,
            CashPocketCard=0,
            CannabisCard=1,
            PrepaidCard=2,
            CashCard=3
        }

        public static Type StringToType(string typeString)
        {
            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower(), ' ', '_');
            switch (lowerCase)
            {
                case "cashpocket_card": type = Type.CashPocketCard; break;
                case "cannabis_card": type = Type.CannabisCard; break;
                case "prepaid_card": type = Type.PrepaidCard; break;
                case "cash_card": type = Type.CashCard; break;
                case "na": type = Type.NA; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.CashPocketCard: typeString = "cashpocket_card"; break;
                case Type.CannabisCard: typeString = "cannabis_card"; break;
                case Type.CashCard: typeString = "cash_card"; break;
                case Type.PrepaidCard: typeString = "prepaid_card"; break;
                case Type.NA: typeString = "na"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }

        public static string TypeToFriendlyString(Type type)
        {
            string typeString = "NA";

            switch (type)
            {
                case Type.CashPocketCard: typeString = "Cashpocket Card"; break;
                case Type.CannabisCard: typeString = "Cannabis Card"; break;
                case Type.CashCard: typeString = "Cash Card"; break;
                case Type.PrepaidCard: typeString = "Prepaid Card"; break;
                case Type.NA: typeString = "NA"; break;
                default: typeString = "NA"; break;
            }

            return typeString;
        }
    }
}
