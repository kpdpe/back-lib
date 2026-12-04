using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class EntryType
    {
        public enum Type
        {
            NA=-1,
            Credit=0,
            Debit=1,
            Charge = 2,
            Deposit =3,
            Withdraw = 4,
            Due = 5,
            PayDown = 6,
        }

        public static Type StringToType(string typeString)
        {
            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "credit": type = Type.Credit; break;
                case "debit": type = Type.Debit; break;
                case "charge": type = Type.Charge; break;
                case "deposit": type = Type.Deposit; break;
                case "withdraw": type = Type.Withdraw; break;
                case "due": type = Type.Due; break;
                case "pay_down": type = Type.PayDown; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.Credit: typeString = "credit"; break;
                case Type.Debit: typeString = "debit"; break;
                case Type.Charge: typeString = "charge"; break;
                case Type.Deposit: typeString = "deposit"; break;
                case Type.Withdraw: typeString = "withdraw"; break;
                case Type.Due: typeString = "due"; break;
                case Type.PayDown: typeString = "pay_down"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }

        public static string TypeToFriendlyString(Type type)
        {
            string typeString = "NA";

            switch (type)
            {
                case Type.Credit: typeString = "Credit"; break;
                case Type.Debit: typeString = "Debit"; break;
                case Type.Charge: typeString = "Charge"; break;
                case Type.Deposit: typeString = "Deposit"; break;
                case Type.Withdraw: typeString = "Withdraw"; break;
                case Type.Due: typeString = "Due"; break;
                case Type.PayDown: typeString = "Pay Down"; break;
                default: typeString = "NA"; break;
            }

            return typeString;
        }
    }
}
