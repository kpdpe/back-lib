using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public sealed class BusinessIndustry
    {
        public enum Industry
        {
            NA=-1,
            FoodServices=0,
            ReligionServices=1,
            UtilityServices=2,
            FinancialServices=3,
            EntertainmentServices=4,
            HealthServices=5,
            PersonalCareServices=6,
            RetailServices=7,
            TicketingServices=8,
            TransportationServices=9,
            GovernmentServices=10,
            InvestmentServices=11
        }

        public static Industry StringToIndustry(string industryString)
        {
            Industry industry = Industry.NA;

            string lowerCase = FormatValue.Replace(industryString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "na": industry = Industry.NA; break;
                case "food_services": industry = Industry.FoodServices; break;
                case "religion_services": industry = Industry.ReligionServices; break;
                case "utility_services": industry = Industry.UtilityServices; break;
                case "financial_services": industry = Industry.FinancialServices; break;
                case "enteraintment_services": industry = Industry.EntertainmentServices; break;
                case "health_services": industry = Industry.HealthServices; break;
                case "personal_care_services": industry = Industry.PersonalCareServices; break;
                case "retail_services": industry = Industry.RetailServices; break;
                case "ticketing_services": industry = Industry.TicketingServices; break;
                case "transportation_services": industry = Industry.TransportationServices; break;
                case "government_services": industry = Industry.GovernmentServices; break;
                case "investment_services": industry = Industry.InvestmentServices; break;
                default: industry = Industry.NA; break;
            }

            return industry;
        }

        public static string IndustryToString(BusinessIndustry.Industry industry)
        {
            string industryString = "na";

            switch (industry)
            {
                case Industry.NA: industryString = "na"; break;
                case Industry.FoodServices: industryString = "food_services"; break;
                case Industry.ReligionServices: industryString = "religion_services"; break;
                case Industry.UtilityServices: industryString = "utility_services"; break;
                case Industry.FinancialServices: industryString = "financial_services"; break;
                case Industry.EntertainmentServices: industryString = "enteraintment_services"; break;
                case Industry.HealthServices: industryString = "health_services"; break;
                case Industry.PersonalCareServices: industryString = "personal_care_services"; break;
                case Industry.RetailServices: industryString = "retail_services"; break;
                case Industry.TicketingServices: industryString = "ticketing_services"; break;
                case Industry.TransportationServices: industryString = "transportation_services"; break;
                case Industry.GovernmentServices: industryString = "government_services"; break;
                case Industry.InvestmentServices: industryString = "investment_services"; break;
                default: industry = Industry.NA; break;
            }

            return industryString;
        }

        public static string IndustryToFriendlyString(BusinessIndustry.Industry industry)
        {
            string industryString = "NA";

            switch (industry)
            {
                case Industry.NA: industryString = "NA"; break;
                case Industry.FoodServices: industryString = "Food Services"; break;
                case Industry.ReligionServices: industryString = "Religion Services"; break;
                case Industry.UtilityServices: industryString = "Utility Services"; break;
                case Industry.FinancialServices: industryString = "Financial Services"; break;
                case Industry.EntertainmentServices: industryString = "Enteraintment Services"; break;
                case Industry.HealthServices: industryString = "Health Services"; break;
                case Industry.PersonalCareServices: industryString = "Personal Care Services"; break;
                case Industry.RetailServices: industryString = "Retail Services"; break;
                case Industry.TicketingServices: industryString = "Ticketing Services"; break;
                case Industry.TransportationServices: industryString = "Transportation Services"; break;
                case Industry.GovernmentServices: industryString = "Government Services"; break;
                case Industry.InvestmentServices: industryString = "Investment Services"; break;
                default: industry = Industry.NA; break;
            }

            return industryString;
        }

        public static List<string> AvailableIndustries()
        {
            return new List<string>()
            {
                { "Food Services" },
                { "Religion Services" },
                { "Utility Services" },
                { "Financial Services" },
                { "Utility Services" },
                { "Enteraintment Services" },
                { "Health Services" },
                { "Personal Care Services" },
                { "Retail Services" },
                { "Ticketing Services" },
                { "Transportation Services" },
                { "Government Services" },
                { "Investment Services" }
            };
        }
    }
}
