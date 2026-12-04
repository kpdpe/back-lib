using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ChannelType
    {
        public enum Type
        {
            Raffle = 1,
            Auction = 2,
            Store = 3,
            Event = 4,
            Class = 5,
            Donate = 6,
            Campaign = 7,
            Workshop = 8,
            Organization = 9
        }

        public static Type StringToType(string typeString)
        {
            Type type = Type.Donate;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
            switch (lowerCase)
            {
                case "ticket": type = Type.Event; break;
                case "event": type = Type.Event; break;
                case "raffle": type = Type.Raffle; break;
                case "auction": type = Type.Auction; break;
                case "donate": type = Type.Donate; break;
                case "offering": type = Type.Donate; break;
                case "give": type = Type.Donate; break;
                case "store": type = Type.Store; break;
                case "class": type = Type.Class; break;
                case "campaign": type = Type.Campaign; break;
                case "workshop": type = Type.Workshop; break;
                case "organization": type = Type.Organization; break;
                default: type = Type.Donate; break;
            }

            return type;
        }

        public static string TypeToString(Type type)
        {
            string typeString = "donate";

            switch (type)
            {
                case Type.Event: typeString = "event"; break;
                case Type.Raffle: typeString = "raffle"; break;
                case Type.Auction: typeString = "auction"; break;
                case Type.Store: typeString = "store"; break;
                case Type.Class: typeString = "class"; break;
                case Type.Donate: typeString = "donate"; break;
                case Type.Campaign: typeString = "campaign"; break;
                case Type.Workshop: typeString = "workshop"; break;
                case Type.Organization: typeString = "organization"; break;
            }

            return typeString;
        }
    }
}
