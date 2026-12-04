using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class EventType
    {
        public enum Type
        {
            NA = -1,
            Ticket = 0,
            Raffle = 1,
            Auction = 2,
            Campaign = 3,
            Store = 4,
            Give = 5,
            SubscriptionPromo = 6,
            ContactList = 7,
            Referral = 8,
            Account = 9,
            Spotlight = 10,
            Event = 11,
            Class = 12,
            Team = 13,
            TeamMember = 14,
            Community = 15,
            SponsorTeam = 16,
        }

        public static Type StringToType(string typeString)
        {
            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
            switch (lowerCase)
            {
                case "na": type = Type.NA; break;
                case "ticket": type = Type.Ticket; break;
                case "raffle": type = Type.Raffle; break;
                case "auction": type = Type.Auction; break;
                case "campaign": type = Type.Campaign; break;
                case "store": type = Type.Store; break;
                case "give": type = Type.Give; break;
                case "subscription-promo": type = Type.SubscriptionPromo; break;
                case "contact-list": type = Type.ContactList; break;
                case "referral": type = Type.Referral; break;
                case "account": type = Type.Account; break;
                case "spotlight": type = Type.Spotlight; break;
                case "event": type = Type.Event; break;
                case "class": type = Type.Class; break;
                case "team": type = Type.Team; break;
                case "team-member": type = Type.TeamMember; break;
                case "community": type = Type.Community; break;
                case "sponsor-team": type = Type.SponsorTeam; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(EventType.Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.NA: typeString = "na"; break;
                case Type.Ticket: typeString = "ticket"; break;
                case Type.Raffle: typeString = "raffle"; break;
                case Type.Auction: typeString = "auction"; break;
                case Type.Campaign: typeString = "campaign"; break;
                case Type.Store: typeString = "store"; break;
                case Type.Give: typeString = "give"; break;
                case Type.SubscriptionPromo: typeString = "subscription-promo"; break;
                case Type.ContactList: typeString = "contact-list"; break;
                case Type.Referral: typeString = "referral"; break;
                case Type.Account: typeString = "account"; break;
                case Type.Spotlight: typeString = "spotlight"; break;
                case Type.Event: typeString = "event"; break;
                case Type.Class: typeString = "class"; break;
                case Type.Team: typeString = "team"; break;
                case Type.TeamMember: typeString = "team-member"; break;
                case Type.Community: typeString = "community"; break;
                case Type.SponsorTeam: typeString = "sponsor-team"; break;
            }

            return typeString;
        }

        public static string TypeToFriendlyString(EventType.Type type)
        {
            string typeString = "NA";

            switch (type)
            {
                case Type.NA: typeString = "NA"; break;
                case Type.Ticket: typeString = "Ticket"; break;
                case Type.Raffle: typeString = "Raffle"; break;
                case Type.Auction: typeString = "Auction"; break;
                case Type.Campaign: typeString = "Campaign"; break;
                case Type.Store: typeString = "Store"; break;
                case Type.Give: typeString = "Give"; break;
                case Type.SubscriptionPromo: typeString = "Subscription Promo"; break;
                case Type.ContactList: typeString = "Contact List"; break;
                case Type.Referral: typeString = "Referral"; break;
                case Type.Account: typeString = "Account"; break;
                case Type.Spotlight: typeString = "Spotlight"; break;
                case Type.Event: typeString = "Event"; break;
                case Type.Class: typeString = "Class"; break;
                case Type.Team: typeString = "Team"; break;
                case Type.Community: typeString = "Community"; break;
                default: typeString = "NA"; break;
            }

            return typeString;
        }
    }
}
