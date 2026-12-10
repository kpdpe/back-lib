using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class CapabilityType
    {
        public enum Type
        {
            NA = -1,
            RecurringGiving = 0, // scheduled giving 
            GiveBack = 1,  // tipping model -- covers processing feed if tip is > processing fee
            GiverCover = 2, // giver covers processing fee 
            Store = 3, // enable selling products 
            Ticket = 4, // enable selling tickets
            Raffle = 5, // enable raffling
            Auction = 6, // enable auction
            CRM = 7, // enable crm
            Reporting = 8,
            Analytics = 9,
            Community = 10,
            Campaign = 11,
            Event = 12,
            Class = 13,
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "recurring_giving": type = Type.RecurringGiving; break;
                case "give_back": type = Type.GiveBack; break;
                case "giver_cover": type = Type.GiverCover; break;
                case "store": type = Type.Store; break;
                case "ticket": type = Type.Ticket; break;
                case "event": type = Type.Event; break;
                case "raffle": type = Type.Raffle; break;
                case "auction": type = Type.Auction; break;
                case "crm": type = Type.CRM; break;
                case "reporting": type = Type.Reporting; break;
                case "analytics": type = Type.Analytics; break;
                case "community": type = Type.Community; break;
                case "campaign": type = Type.Campaign; break;
                case "class": type = Type.Class; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(CapabilityType.Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.RecurringGiving: typeString = "recurring_giving";  break;
                case Type.GiveBack: typeString = "give_back"; break;
                case Type.GiverCover: typeString = "giver_cover"; break;
                case Type.Store: typeString = "store"; break;
                case Type.Ticket: typeString = "ticket"; break;
                case Type.Event: typeString = "event"; break;
                case Type.Raffle: typeString = "raffle"; break;
                case Type.Auction: typeString = "auction"; break;
                case Type.CRM: typeString = "crm"; break;
                case Type.Reporting: typeString = "reporting"; break;
                case Type.Analytics: typeString = "analytics"; break;
                case Type.Community: typeString = "community"; break;
                case Type.Campaign: typeString = "campaign"; break;
                case Type.Class: typeString = "class"; break;
                default: type = Type.NA; break;
            }

            return typeString;
        }
    }
}
