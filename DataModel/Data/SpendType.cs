using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class SpendType
    {
        public enum Type
        {
            NA=-1,
            Entertainment=0,
            FoodAndDrinks=1,
            Gas=2,
            Giving=3,
            Donate=4,
            Bills=5,
            PersonalCare=6,
            HealthCare=7,
            Grocery=8,
            Shopping=9
        }

        public static Type StringToType(string typeString)
        {
            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "na": type = Type.NA; break;
                case "entertainment": type = Type.Entertainment; break;
                case "food_drinks": type = Type.FoodAndDrinks; break;
                case "gas": type = Type.Gas; break;
                case "giving": type = Type.Giving; break;
                case "donate": type = Type.Donate; break;
                case "bills": type = Type.Bills; break;
                case "personal_care": type = Type.PersonalCare; break;
                case "health_care": type = Type.HealthCare; break;
                case "grocery": type = Type.Grocery; break;
                case "shopping": type = Type.Shopping; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(Type type)
        {
            string typeString = "";

            switch (type)
            {
                case Type.NA: typeString = "na"; break;
                case Type.Entertainment: typeString = "entertainment"; break;
                case Type.FoodAndDrinks: typeString = "food_drinks"; break;
                case Type.Gas: typeString = "gas"; break;
                case Type.Giving: typeString = "giving"; break;
                case Type.Donate: typeString = "donate"; break;
                case Type.Bills: typeString = "bills"; break;
                case Type.PersonalCare: typeString = "personal_care"; break;
                case Type.HealthCare: typeString = "health_care"; break;
                case Type.Grocery: typeString = "grocery"; break;
                case Type.Shopping: typeString = "shopping"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }

        public static string TypeToFriendlyString(Type type)
        {
            string typeString = "NA";

            switch (type)
            {
                case Type.NA: typeString = "NA"; break;
                case Type.Entertainment: typeString = "Entertainment"; break;
                case Type.FoodAndDrinks: typeString = "Food and Drinks"; break;
                case Type.Gas: typeString = "Gas"; break;
                case Type.Giving: typeString = "Giving"; break;
                case Type.Donate: typeString = "Donate"; break;
                case Type.Bills: typeString = "Bills"; break;
                case Type.PersonalCare: typeString = "Personal Care"; break;
                case Type.HealthCare: typeString = "Health Care"; break;
                case Type.Grocery: typeString = "Grocery"; break;
                case Type.Shopping: typeString = "Shopping"; break;
                default: typeString = "NA"; break;
            }

            return typeString;
        }
    }
}
