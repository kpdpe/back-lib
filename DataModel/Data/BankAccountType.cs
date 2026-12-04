using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class BankAccountType
    {
        public enum Type
        {
            NA = -1,
            Individual = 0,
            Business = 1,
            Checking = 2,
            Savings = 3
        }

        public static Type StringToType(string type)
        {
            Type bankAccountType = Type.NA;

            string lowerCase = FormatValue.Replace(type.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "individual": bankAccountType = Type.Individual; break;
                case "business": bankAccountType = Type.Business; break;
                case "checking": bankAccountType = Type.Checking; break;
                case "savings": bankAccountType = Type.Savings; break;
                default: bankAccountType = Type.NA; break;
            }

            return bankAccountType;
        }

        public static string TypeToString(Type bankAccountType)
        {
            string typeString = "na";

            switch (bankAccountType)
            {
                case Type.Individual: typeString = "individual"; break;
                case Type.Business: typeString = "business"; break;
                case Type.Checking: typeString = "checking"; break;
                case Type.Savings: typeString = "savings"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }
    }
}
