using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class ServiceType
    {
        public enum Type
        {
            NA = -1,
            Store = 0,
            Event = 1,
            CRM = 2,
            Raffle = 3,
            Auction=4, 
            Class = 5, 
            Community = 6
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "na": type = Type.NA; break;
                case "store": type = Type.Store; break;
                case "event": type = Type.Event; break;
                case "crm": type = Type.CRM; break;
                case "raffle": type = Type.Raffle; break;
                case "auction": type = Type.Auction; break;
                case "class": type = Type.Class; break;
                case "community": type = Type.Community; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(ServiceType.Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.NA: typeString = "na"; break;
                case Type.Store: typeString = "store"; break;
                case Type.Event: typeString = "event"; break;
                case Type.CRM: typeString = "crm"; break;
                case Type.Raffle: typeString = "raffle"; break;
                case Type.Auction: typeString = "auction"; break;
                case Type.Class: typeString = "class"; break;
                case Type.Community: typeString = "community"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }

        public static string TypeToFriendlyString(ServiceType.Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.NA: typeString = "na"; break;
                case Type.Store: typeString = "Store"; break;
                case Type.Event: typeString = "Event"; break;
                case Type.CRM: typeString = "CRM"; break;
                case Type.Raffle: typeString = "Raffle"; break;
                case Type.Auction: typeString = "Auction"; break;
                case Type.Class: typeString = "Class"; break;
                case Type.Community: typeString = "Community"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }
    }
}
