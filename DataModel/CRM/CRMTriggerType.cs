using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class CRMTriggerType
    {
        public enum Type
        {
            NA = 0,
            Anniversay = 1,
            Birthday = 2,
            DonationLapsed = 3,
            HolidayGreeting = 4,
            LargeDonation = 5, 
            PledgeLapsed = 6,
            PledgeReminder = 7, 
            RecurringRenewal = 8,
            OpenCampaign = 9,
            OpenEvent = 10,
            OpenAuction = 11,
            OpenRaffle = 12,
            OpenStore = 13,
            NewYear=14,
            OpenAccount = 15,
            RecurringCreated = 16,
            SponsorshipCreated = 17,
            CloseAccount = 18,
            CloseCampaign = 19,
            CloseEvent = 20,
            CloseAuction = 21,
            CloseRaffle = 22,
            CloseStore = 23,
            PledgeLapsedUrgent = 24,
            OpenClass = 25,
            CloseClass = 26,
            ClassOver = 27
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "na": type = Type.NA; break;
                case "anniversary": type = Type.Anniversay; break;
                case "birthday": type = Type.Birthday; break;
                case "donation_lapsed": type = Type.DonationLapsed; break;
                case "holiday_greeting": type = Type.HolidayGreeting; break;
                case "large_donation": type = Type.LargeDonation; break;
                case "pledge_lapsed": type = Type.PledgeLapsed; break;
                case "pledge_reminder": type = Type.PledgeReminder; break;
                case "recurring_renewal": type = Type.RecurringRenewal; break;
                case "open_campaign": type = Type.OpenCampaign; break;
                case "close_campaign": type = Type.CloseCampaign; break;
                case "open_event": type = Type.OpenEvent; break;
                case "close_event": type = Type.CloseEvent; break;
                case "open_auction": type = Type.OpenAuction; break;
                case "close_auction": type = Type.CloseAuction; break;
                case "open_raffle": type = Type.OpenRaffle; break;
                case "close_raffle": type = Type.CloseRaffle; break;
                case "open_store": type = Type.OpenStore; break;
                case "close_store": type = Type.CloseStore; break;
                case "new_year": type = Type.NewYear; break;
                case "open_account": type = Type.OpenAccount; break;
                case "close_account": type = Type.CloseAccount; break;
                case "recurring_created": type = Type.RecurringCreated; break;
                case "sponsorship_created": type = Type.SponsorshipCreated; break;
                case "pledge_lapsed_urgent": type = Type.PledgeLapsedUrgent; break;
                case "open_class": type = Type.OpenClass; break;
                case "close_class": type = Type.CloseClass; break;
                case "class_over": type = Type.ClassOver; break;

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
                case Type.Anniversay: typeString = "anniversary"; break;
                case Type.Birthday: typeString = "birthday"; break;
                case Type.DonationLapsed: typeString = "donation_lapsed"; break;
                case Type.HolidayGreeting: typeString = "holiday_greeting"; break;
                case Type.LargeDonation: typeString = "large_donation"; break;
                case Type.PledgeLapsed: typeString = "pledge_lapsed"; break;
                case Type.PledgeLapsedUrgent: typeString = "pledge_lapsed_urgent"; break;
                case Type.PledgeReminder: typeString = "pledge_reminder"; break;
                case Type.RecurringRenewal: typeString = "recurring_renewal"; break;
                case Type.OpenCampaign: typeString = "open_campaign"; break;
                case Type.CloseCampaign: typeString = "close_campaign"; break;
                case Type.OpenEvent: typeString = "open_event"; break;
                case Type.CloseEvent: typeString = "close_event"; break;
                case Type.OpenAuction: typeString = "open_auction"; break;
                case Type.CloseAuction: typeString = "close_auction"; break;
                case Type.OpenRaffle: typeString = "open_raffle"; break;
                case Type.CloseRaffle: typeString = "close_raffle"; break;
                case Type.OpenStore: typeString = "open_store"; break;
                case Type.CloseStore: typeString = "close_store"; break;
                case Type.NewYear: typeString = "new_year"; break;
                case Type.OpenAccount: typeString = "open_account"; break;
                case Type.CloseAccount: typeString = "close_account"; break;
                case Type.RecurringCreated: typeString = "recurring_created"; break;
                case Type.SponsorshipCreated: typeString = "sponsorship_created"; break;
                case Type.OpenClass: typeString = "open_class"; break;
                case Type.CloseClass: typeString = "close_class"; break;
                case Type.ClassOver: typeString = "class_over"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }
    }
}
