using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public sealed class ChargeCardType
    {
        public enum Type
        {
            NA=-1,
            Credit=0,
            Debit=1,
            Prepaid=2
        }

        public static Type StringToType(string type)
        {
            Type chargeCardType = Type.NA;

            string lowerCase = FormatValue.Replace(type.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "credit": chargeCardType = Type.Credit; break;
                case "debit": chargeCardType = Type.Debit; break;
                case "prepaid": chargeCardType = Type.Prepaid; break;
                default: chargeCardType = Type.NA; break;
            }

            return chargeCardType;
        }

        public static string TypeToString(ChargeCardType.Type chargeCardType)
        {
            string chargeCardString = "na";

            switch (chargeCardType)
            {
                case Type.Credit: chargeCardString = "credit"; break;
                case Type.Debit: chargeCardString = "debit"; break;
                case Type.Prepaid: chargeCardString = "prepaid"; break;
                default: chargeCardString = "na"; break;
            }

            return chargeCardString;
        }

        public static string TypeToFriendlyString(ChargeCardType.Type chargeCardType)
        {
            string chargeCardString = "NA";

            switch (chargeCardType)
            {
                case Type.Credit: chargeCardString = "Credit"; break;
                case Type.Debit: chargeCardString = "Debit"; break;
                case Type.Prepaid: chargeCardString = "Prepaid"; break;
                default: chargeCardString = "NA"; break;
            }

            return chargeCardString;
        }

        public static List<string> AvailableTypes()
        {
            return new List<string>()
            {
                { "Credit" },
                { "Debit" },
                { "Prepaid" }
            };
        }
    }
}
