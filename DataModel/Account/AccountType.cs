using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class AccountType
    {
        public enum Type
        {
            NA=-1,
            User=0,
            Merchant=1,
            Individual=2,
            Company=3,
            Organization=4,
            Location=5,
            Investor=6,
            Sponsor=7,
            Admin=8,
            Staff=9,
            Member=10,
            Nonprofit = 11
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "na": type = Type.NA; break;
                case "user": type = Type.User; break;
                case "merchant": type = Type.Merchant; break;
                case "individual": type = Type.Individual; break;
                case "company": type = Type.Company; break;
                case "organization": type = Type.Organization; break;
                case "location": type = Type.Location; break;
                case "investor": type = Type.Investor; break;
                case "sponsor": type = Type.Sponsor; break;
                case "admin": type = Type.Admin; break;
                case "staff": type = Type.Staff; break;
                case "member": type = Type.Member; break;
                case "non_profit": type = Type.Nonprofit; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(AccountType.Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.NA: typeString = "na"; break;
                case Type.User: typeString = "user"; break;
                case Type.Merchant: typeString = "merchant"; break;
                case Type.Individual: typeString = "individual"; break;
                case Type.Company: typeString = "company"; break;
                case Type.Organization: typeString = "organization"; break;
                case Type.Location: typeString = "location"; break;
                case Type.Investor: typeString = "investor"; break;
                case Type.Sponsor: typeString = "sponsor"; break;
                case Type.Admin: typeString = "admin"; break;
                case Type.Staff: typeString = "staff"; break;
                case Type.Member: typeString = "member"; break;
                case Type.Nonprofit: typeString = "non_profit"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }

        public static string TypeToFriendlyString(AccountType.Type type)
        {
            string typeString = "NA";

            switch (type)
            {
                case Type.NA: typeString = "NA"; break;
                case Type.User: typeString = "User"; break;
                case Type.Merchant: typeString = "Merchant"; break;
                case Type.Individual: typeString = "Individual"; break;
                case Type.Company: typeString = "Company"; break;
                case Type.Organization: typeString = "Organization"; break;
                case Type.Location: typeString = "Location"; break;
                case Type.Investor: typeString = "Investor"; break;
                case Type.Sponsor: typeString = "Sponsor"; break;
                case Type.Admin: typeString = "Admin"; break;
                case Type.Staff: typeString = "Staff"; break;
                case Type.Member: typeString = "Member"; break;
                case Type.Nonprofit: typeString = "Nonprofit"; break;
                default: typeString = "NA"; break;
            }

            return typeString;
        }

        public static List<string> AvailableAccountTypes()
        {
            return new List<string>()
            {
                { "User" },
                { "Merchant" },
                { "Individual" },
                { "Company" },
                { "Organization" },
                { "Location" },
                { "Sponsor" },
                { "Admin" }
            };
        }
    }
}
