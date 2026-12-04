using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class AddOnItemType
    {
        public enum Type
        {
            AI = 1,
            Auction = 2,
            BI = 3,
            Branding = 4,
            Class = 5,
            Contact = 6,
            Email = 7,
            Event = 8, 
            Raffle = 9,
            Store = 10,
            Support = 11,
            Staff = 12,
            Campaign = 13,
            Ticket = 14,
            SMSCredits = 15

        }

        public static Type StringToType(string type)
        {
            Type addOnItemType = Type.Support;

            string lowerCase = FormatValue.Replace(type.ToLower().Trim(), ' ', '_');
            switch (lowerCase)
            {
                case "ai": addOnItemType = Type.AI; break;
                case "bi": addOnItemType = Type.BI; break;
                case "auction": addOnItemType = Type.Auction; break;
                case "event": addOnItemType = Type.Event; break;
                case "ticket": addOnItemType = Type.Event; break;
                case "store": addOnItemType = Type.Store; break;
                case "raffle": addOnItemType = Type.Raffle; break;
                case "class": addOnItemType = Type.Class; break;
                case "branding": addOnItemType = Type.Branding; break;
                case "contact": addOnItemType = Type.Contact; break;
                case "email": addOnItemType = Type.Email; break;
                case "support": addOnItemType = Type.Support; break;
                case "staff": addOnItemType = Type.Staff; break;
                case "campaign": addOnItemType = Type.Campaign; break;
                case "sms-credits": addOnItemType = Type.SMSCredits; break;
                default: addOnItemType = Type.Support; break;
            }

            return addOnItemType;
        }

        public static string TypeToString(Type addOnItemType)
        {
            string typeString = "support";

            switch (addOnItemType)
            {
                case Type.AI: typeString = "ai"; break;
                case Type.BI: typeString = "bi"; break;
                case Type.Auction: typeString = "auction"; break;
                case Type.Branding: typeString = "branding"; break;
                case Type.Class: typeString = "class"; break;
                case Type.Contact: typeString = "contact"; break;
                case Type.Email: typeString = "email"; break;
                case Type.Event: typeString = "event"; break;
                case Type.Raffle: typeString = "raffle"; break;
                case Type.Store: typeString = "store"; break;
                case Type.Support: typeString = "support"; break;
                case Type.Staff: typeString = "staff"; break;
                case Type.Campaign: typeString = "campaign"; break;
                case Type.SMSCredits: typeString = "sms-credits"; break;
                default: addOnItemType = Type.Support; break;
            }

            return typeString;
        }
    }
}
