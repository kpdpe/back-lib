using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class SchedulePaymentType
    {
        public enum Type
        {
            Donation = 0,
            Pledge = 1,
            Subscription = 2,
            SubscriptionAddOn = 3
        }

        public static Type StringToType(string typeString)
        {
            Type type = Type.Donation;
            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "donation": type = Type.Donation; break;
                case "pledge": type = Type.Pledge; break;
                case "subscription": type = Type.Subscription; break;
                case "bill": type = Type.Subscription; break;
                case "subscription_addon": type = Type.SubscriptionAddOn; break;
                default: type = Type.Donation; break;
            }

            return type;
        }

        public static string TypeToString(Type type)
        {
            string typeString = "donation";
            switch (type)
            {
                case Type.Donation: typeString = "donation"; break;
                case Type.Pledge: typeString = "pledge"; break;
                case Type.Subscription: typeString = "subscription"; break;
                case Type.SubscriptionAddOn: typeString = "subscription_addon"; break;
                default: typeString = "donation"; break;
            }

            return typeString;
        }
    }
}
