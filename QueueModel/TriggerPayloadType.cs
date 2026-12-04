using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Queue.Model
{
    public class TriggerPayloadType
    {
        public enum Type
        {
            NA = -1,
            OpenAccount = 0,
            CloseAccount = 1,      
            OpenCampaign = 2,
            CloseCampaign = 3,
            OpenStore = 4,
            CloseStore = 5, 
            OpenEvent = 6,
            CloseEvent = 7,
            RecurringCreated = 8,
            SponsorshipCreated = 9
        }

        public static Type StringToType(string typeString)
        {
            Type type = Type.NA;


            // convert to lowercase and replace empty space to underscore to handle friendly name 
            string lowerCase = FormatValue.Replace(typeString.ToLower(), ' ', '_');
            switch (lowerCase)
            {

                case "na": type = Type.NA; break;
                case "open_account": type = Type.OpenAccount; break;
                case "close_account": type = Type.CloseAccount; break;
                case "open_campaign": type = Type.OpenCampaign; break;
                case "close_campaign": type = Type.CloseCampaign; break;
                case "open_store": type = Type.OpenStore; break;
                case "close_store": type = Type.CloseStore; break;
                case "open_event": type = Type.OpenEvent; break;
                case "close_event": type = Type.CloseEvent; break;
                case "recurring_created": type = Type.RecurringCreated; break;
                case "sponsorship_created": type = Type.SponsorshipCreated; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.OpenAccount: typeString = "open_account"; break;
                case Type.CloseAccount: typeString = "close_account"; break;
                case Type.OpenCampaign: typeString = "open_campaign"; break;
                case Type.CloseCampaign: typeString = "close_campaign"; break;
                case Type.OpenStore: typeString = "open_store"; break;
                case Type.CloseStore: typeString = "close_store"; break;
                case Type.OpenEvent: typeString = "open_event"; break;
                case Type.CloseEvent: typeString = "close_event"; break;
                case Type.RecurringCreated: typeString = "recurring_created"; break;
                case Type.SponsorshipCreated: typeString = "sponsorship_created"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }
    }
}
