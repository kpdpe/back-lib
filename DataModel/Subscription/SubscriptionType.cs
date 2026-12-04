using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class SubscriptionType
    {
        public enum Type
        {
            Free = 0,
            Basic = 1,
            Premium = 3,
            Essential = 5,
            Professional = 7,
            Enterprise = 8,
            Trial = 9,
            Start = 10,
            Scale = 11,
            Grow = 12,
            Engage = 13,
            Impact = 14,
            Custom = 15,
        }

        public static Type StringToType(string type)
        {
            Type subscriptionType = Type.Start;

            string lowerCase = FormatValue.Replace(type.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "free": subscriptionType = Type.Free; break;
                case "basic": subscriptionType = Type.Basic; break;
                case "premium": subscriptionType = Type.Premium; break;
                case "essential": subscriptionType = Type.Essential; break;
                case "professional": subscriptionType = Type.Professional; break;
                case "enterprise": subscriptionType = Type.Enterprise; break;
                case "trial": subscriptionType = Type.Trial; break;
                case "start": subscriptionType = Type.Start; break;
                case "scale": subscriptionType = Type.Scale; break;
                case "grow": subscriptionType = Type.Grow; break;
                case "engage": subscriptionType = Type.Engage; break;
                case "impact": subscriptionType = Type.Impact; break;
                case "custom": subscriptionType = Type.Custom; break;
                default: subscriptionType = Type.Start; break;
            }

            return subscriptionType;
        }

        public static string TypeToString(SubscriptionType.Type subscriptionType)
        {
            string typeString = "start";

            switch (subscriptionType)
            {
                case Type.Free: typeString = "free"; break;
                case Type.Basic: typeString = "basic"; break;
                case Type.Premium: typeString = "premium"; break;
                case Type.Essential: typeString = "essential"; break;
                case Type.Professional: typeString = "professional"; break;
                case Type.Enterprise: typeString = "enterprise"; break;
                case Type.Trial: typeString = "trial"; break;
                case Type.Start: typeString = "start"; break;
                case Type.Scale: typeString = "scale"; break;
                case Type.Grow: typeString = "grow"; break;
                case Type.Engage: typeString = "engage"; break;
                case Type.Impact: typeString = "impact"; break;
                case Type.Custom: typeString = "custom"; break;
                default: typeString = "free"; break;
            }

            return typeString;
        }

        public static string TypeToFriendlyString(Type subscriptionType)
        {
            string typeString = "";

            switch (subscriptionType)
            {
                case Type.Free: typeString = "Free"; break;
                case Type.Basic: typeString = "Basic"; break;
                case Type.Premium: typeString = "Premium"; break;
                case Type.Essential: typeString = "Essential"; break;
                case Type.Professional: typeString = "Professional"; break;
                case Type.Enterprise: typeString = "Enterprise"; break;
                case Type.Trial: typeString = "Trial"; break;
                case Type.Start: typeString = "Start"; break;
                case Type.Scale: typeString = "Scale"; break;
                case Type.Grow: typeString = "Grow"; break;
                case Type.Engage: typeString = "Engage"; break;
                case Type.Impact: typeString = "Impact"; break;
                case Type.Custom: typeString = "Custom"; break;
                default: typeString = "Free"; break;
            }

            return typeString;
        }
    }
}
