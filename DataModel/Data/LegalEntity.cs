using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class LegalEntity
    {
        public enum Type
        {
            NA,
            Individual,
            Company,
            NonProfit,
            Government
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "na": type = Type.NA; break;
                case "individual": type = Type.Individual; break;
                case "company": type = Type.Company; break;
                case "non_profit": type = Type.NonProfit; break;
                case "government": type = Type.Government; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(LegalEntity.Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.NA: typeString = "na"; break;
                case Type.Individual: typeString = "individual"; break;
                case Type.Company: typeString = "company"; break;
                case Type.NonProfit: typeString = "non_profit"; break;
                case Type.Government: typeString = "government_entity"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }

        public static string TypeToFriendlyString(LegalEntity.Type type)
        {
            string typeString = "NA";

            switch (type)
            {
                case Type.NA: typeString = "NA"; break;
                case Type.Individual: typeString = "Individual"; break;
                case Type.Company: typeString = "Company"; break;
                case Type.NonProfit: typeString = "Non Profit"; break;
                case Type.Government: typeString = "Government Entity"; break;
                default: typeString = "NA"; break;
            }

            return typeString;
        }
    }
}
