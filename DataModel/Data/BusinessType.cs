using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class BusinessType
    {
        public enum Type
        {
            NA=-1,
            Restaurant=0,
            Church=1,
            Gas=2,
            Electric=3,
            Water=4,
            Cannabis=5,
            HairSalon=6,
            NailSalon=7,
            MassageParlor=8,
            GroceryStore=9,
            RetailStore=10,
            Theatre=11,
            MobileWallet=12,
            Investment=13,
            NonprofitStore =14,
            EventTicket = 15,
            DonorCRM = 16
        }

        public static Type StringToType(string typeString)
        {
            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "na": type = Type.NA; break;
                case "restaurant": type = Type.Restaurant; break;
                case "church": type = Type.Church; break;
                case "gas": type = Type.Gas; break;
                case "electric": type = Type.Electric; break;
                case "water": type = Type.Water; break;
                case "cannabis": type = Type.Cannabis; break;
                case "hair_salon": type = Type.HairSalon; break;
                case "nail_salon": type = Type.NailSalon; break;
                case "massage_parlor": type = Type.MassageParlor; break;
                case "grocery_store": type = Type.GroceryStore; break;
                case "retail_store": type = Type.RetailStore; break;
                case "theatre": type = Type.Theatre; break;
                case "mobile_wallet": type = Type.MobileWallet; break;
                case "investment": type = Type.Investment; break;
                case "nonprofit_store": type = Type.NonprofitStore; break;
                case "event_ticket": type = Type.EventTicket; break;
                case "donor_crm": type = Type.DonorCRM; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(BusinessType.Type type)
        {
            string typeString = "";

            switch (type)
            {
                case Type.NA: typeString = "na"; break;
                case Type.Restaurant: typeString = "restaurant"; break;
                case Type.Church: typeString = "church"; break;
                case Type.Gas: typeString = "gas"; break;
                case Type.Electric: typeString = "electric"; break;
                case Type.Water: typeString = "water"; break;
                case Type.Cannabis: typeString = "cannabis"; break;
                case Type.HairSalon: typeString = "hair_salon"; break;
                case Type.NailSalon: typeString = "nail_salon"; break;
                case Type.MassageParlor: typeString = "massage_parlor"; break;
                case Type.GroceryStore: typeString = "grocery_store"; break;
                case Type.RetailStore: typeString = "retail_store"; break;
                case Type.Theatre: typeString = "theatre"; break;
                case Type.MobileWallet: typeString = "mobile_wallet"; break;
                case Type.Investment: typeString = "investment"; break;
                case Type.NonprofitStore: typeString = "nonprofit_store"; break;
                case Type.EventTicket: typeString = "event_ticket"; break;
                case Type.DonorCRM: typeString = "donor_crm"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }

        public static string TypeToFriendlyString(BusinessType.Type type)
        {
            string typeString = "NA";

            switch (type)
            {
                case Type.NA: typeString = "NA"; break;
                case Type.Restaurant: typeString = "Restaurant"; break;
                case Type.Church: typeString = "Church"; break;
                case Type.Gas: typeString = "Gas"; break;
                case Type.Electric: typeString = "Electric"; break;
                case Type.Water: typeString = "Water"; break;
                case Type.Cannabis: typeString = "Cannabis"; break;
                case Type.HairSalon: typeString = "Hair Salon"; break;
                case Type.NailSalon: typeString = "Nail Salon"; break;
                case Type.MassageParlor: typeString = "Massage Parlor"; break;
                case Type.GroceryStore: typeString = "Grocery Store"; break;
                case Type.RetailStore: typeString = "Retail Store"; break;
                case Type.Theatre: typeString = "Theatre"; break;
                case Type.MobileWallet: typeString = "Mobile Wallet"; break;
                case Type.Investment: typeString = "Investment"; break;
                case Type.NonprofitStore: typeString = "Nonprofit Store"; break;
                case Type.EventTicket: typeString = "Event Ticket"; break;
                case Type.DonorCRM: typeString = "Donor CRM"; break;
                default: typeString = "NA"; break;
            }

            return typeString;
        }

        public static List<string> AvailableBusinessTypes()
        {
            return new List<string>()
            {
                { "Restaurant" },
                { "Hair Salon" },
                { "Nail Salon" },
                { "Massage Parlor" },
                { "Grocery Store" },
                { "Retail Store" },
                { "Theatre" },
                { "Church" },
                { "Gas" },
                { "Electric" },
                { "Water" },
                { "Cannabis" },
                { "Investment" },
                { "Nonprofit Store" },
                { "Event Ticket" },
                { "Donor CRM" },
            };
        }

        public static string Industry(string businessType)
        {
            string industryString = DefaultValue.EMPTY_STRING;

            BusinessIndustry.Industry industry = BusinessIndustry.Industry.NA;

            string lowerCase = FormatValue.Replace(businessType.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "restaurant": industry = BusinessIndustry.Industry.FoodServices; break;
                case "church": industry = BusinessIndustry.Industry.ReligionServices; break;
                case "gas": industry = BusinessIndustry.Industry.TransportationServices; break;
                case "electric": industry = BusinessIndustry.Industry.UtilityServices; break;
                case "water": industry = BusinessIndustry.Industry.UtilityServices; break;
                case "cannabis": industry = BusinessIndustry.Industry.HealthServices; break;
                case "hair_salon": industry = BusinessIndustry.Industry.PersonalCareServices; break;
                case "nail_salon": industry = BusinessIndustry.Industry.PersonalCareServices; break;
                case "massage_parlor": industry = BusinessIndustry.Industry.PersonalCareServices; break;
                case "grocery_store": industry = BusinessIndustry.Industry.RetailServices; break;
                case "retail_store": industry = BusinessIndustry.Industry.RetailServices; break;
                case "theatre": industry = BusinessIndustry.Industry.EntertainmentServices; break;
                case "mobile_wallet": industry = BusinessIndustry.Industry.FinancialServices; break;
            }

            return industryString = BusinessIndustry.IndustryToString(industry); ;
        }
    }
}
