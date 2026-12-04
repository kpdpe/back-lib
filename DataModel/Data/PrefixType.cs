using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class PrefixType
    {
        public enum Type
        {
            NA = -1,
            Campaign = 0,
            Raffle = 1,
            Auction = 2,
            Event = 3,
            Store = 4,
            Class = 5,
            Contact = 6,
            EventOrder = 7,
            StoreOrder = 8,
            ClassOrder = 9,
            RaffleOrder = 10,
            Referral = 11,
            Team = 12,
            Community = 13,
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
            switch (lowerCase)
            {
                case "na": type = Type.NA; break;
                case "CMP": type = Type.Campaign; break;
                case "RFL": type = Type.Raffle; break;
                case "AUC": type = Type.Auction; break;
                case "EVT": type = Type.Event; break;
                case "CLS": type = Type.Class; break;
                case "CNT": type = Type.Contact; break;
                case "STR": type = Type.Store; break;
                case "EVO": type = Type.EventOrder; break;
                case "STO": type = Type.StoreOrder; break;
                case "CLO": type = Type.ClassOrder; break;
                case "RFO": type = Type.RaffleOrder; break;
                case "REF": type = Type.Referral; break;
                case "TEM": type = Type.Team; break;
                case "CMY": type = Type.Community; break;

                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.NA: typeString = "na"; break;
                case Type.Campaign: typeString = "CMP"; break;
                case Type.Raffle: typeString = "RFL";  break;
                case Type.Auction: typeString = "AUC";  break;
                case Type.Event: typeString = "EVT";  break;
                case Type.Class: typeString = "CLS";  break;
                case Type.Contact: typeString = "CNT";  break;
                case Type.Store: typeString = "STR";  break;
                case Type.EventOrder: typeString = "EVO";  break;
                case Type.StoreOrder: typeString = "STO";  break;
                case Type.ClassOrder: typeString = "CLO";  break;
                case Type.RaffleOrder: typeString = "RFO";  break;
                case Type.Referral: typeString = "REF";  break;
                case Type.Team: typeString = "TEM";  break;
                case Type.Community: typeString = "CMY"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }
    }
}
