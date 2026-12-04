using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class VideoType
    {
        public enum Type
        {
            NA = -1,
            Bulletin = 0,
            Campaign = 1,
            Tutorial = 2,
            Organization = 3,
            Testimonial = 4,
            TicketEvent = 5,
            Store = 6
        }

        public static Type StringToType(string typeString)
        {
            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "campaign": type = Type.Campaign; break;
                case "organization": type = Type.Organization; break;
                case "bulletin": type = Type.Bulletin; break;
                case "ticketevent": type = Type.TicketEvent; break;
                case "testimonial": type = Type.Testimonial; break;
                case "tutorial": type = Type.Tutorial; break;
                case "store": type = Type.Store; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.Campaign: typeString = "campaign"; break;
                case Type.Organization: typeString = "organization"; break;
                case Type.Bulletin: typeString = "bulletin"; break;
                case Type.Store: typeString = "store"; break;
                case Type.TicketEvent: typeString = "ticketevent"; break;
                case Type.Tutorial: typeString = "tutorial"; break;
                case Type.Testimonial: typeString = "testimonial"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }
    }
}
