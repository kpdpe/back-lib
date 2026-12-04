using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class OverviewCycle
    {
        public enum Type
        {
            Daily,
            Weekly,
            Monthly,
            Yearly
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.Daily;

            string lowerCase = FormatValue.Replace(typeString.ToLower(), ' ', '_');
            switch (lowerCase)
            {
                case "daily": type = Type.Daily; break;
                case "weekly": type = Type.Weekly; break;
                case "monthly": type = Type.Monthly; break;
                case "yearly": type = Type.Yearly; break;
                default: type = Type.Daily; break;
            }

            return type;
        }

        public static string TypeToString(OverviewCycle.Type type)
        {
            string typeString = "daily";

            switch (type)
            {
                case Type.Daily: typeString = "daily"; break;
                case Type.Weekly: typeString = "weekly"; break;
                case Type.Monthly: typeString = "monthly"; break;
                case Type.Yearly: typeString = "yearly"; break;
                default: typeString = "daily"; break;
            }

            return typeString;
        }
    }
}
