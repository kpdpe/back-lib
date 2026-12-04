using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class JournalEntryType
    {
        public enum Type
        {
            NA=-1,
            Debit=0,
            Credit=1
        }

        public static Type StringToType(string type)
        {
            Type entryType = Type.NA;

            string lowerCase = FormatValue.Replace(type.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "debit": entryType = Type.Debit; break;
                case "credit": entryType = Type.Credit; break;
                default: entryType = Type.NA; break;
            }

            return entryType;
        }

        public static string TypeToString(JournalEntryType.Type entryType)
        {
            string typeString = "na";

            switch (entryType)
            {
                case Type.Debit: typeString = "debit"; break;
                case Type.Credit: typeString = "credit"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }

        public static string TypeToFriendlyString(JournalEntryType.Type entryType)
        {
            string typeString = "NA";

            switch (entryType)
            {
                case Type.Debit: typeString = "Debit"; break;
                case Type.Credit: typeString = "Credit"; break;
                default: typeString = "NA"; break;
            }

            return typeString;
        }
    }
}
