using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class MembershipType
    {
        public enum Type
        {
            NA=-1,
            Free=0,
            Basic=1,
            Plus=2,
            Premium=3,
            PremiumPlus=4,
            Individual=5
        }

        public static Type StringToType(string type)
        {
            Type membershipType = Type.NA;

            string lowerCase = FormatValue.Replace(type.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "free": membershipType = Type.Free; break;
                case "basic": membershipType = Type.Basic; break;
                case "plus": membershipType = Type.Plus; break;
                case "premium": membershipType = Type.Premium; break;
                case "premium_plus": membershipType = Type.PremiumPlus; break;
                case "individual": membershipType = Type.Individual; break;
                case "na": membershipType = Type.NA; break;
                default: membershipType = Type.NA; break;
            }

            return membershipType;
        }

        public static string TypeToString(MembershipType.Type membershipType)
        {
            string typeString = "NA";

            switch (membershipType)
            {
                case Type.Free: typeString = "free"; break;
                case Type.Basic: typeString = "basic"; break;
                case Type.Plus: typeString = "plus"; break;
                case Type.Premium: typeString = "premium"; break;
                case Type.PremiumPlus: typeString = "premium_plus"; break;
                case Type.Individual: typeString = "individual"; break;
                case Type.NA: typeString = "na"; break;
                default: membershipType = Type.NA; break;
            }

            return typeString;
        }

        public static string TypeToFriendlyString(MembershipType.Type membershipType)
        {
            string typeString = "NA";

            switch (membershipType)
            {
                case Type.Free: typeString = "Free"; break;
                case Type.Basic: typeString = "Basic"; break;
                case Type.Plus: typeString = "Plus"; break;
                case Type.Premium: typeString = "Premium"; break;
                case Type.PremiumPlus: typeString = "Premium Plus"; break;
                case Type.Individual: typeString = "Individual"; break;
                case Type.NA: typeString = "Not Available"; break;
                default: membershipType = Type.NA; break;
            }

            return typeString;
        }
    }
}
