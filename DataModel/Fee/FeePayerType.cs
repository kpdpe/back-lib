using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class FeePayerType
    {
        public enum Type
        {
            NA = -1,
            Sender = 0,
            Receiver = 1,
            Organization = 2, 
            Consumer = 3
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower(), ' ', '_');
            switch (lowerCase)
            {
                case "na": type = Type.NA; break;
                case "sender": type = Type.Sender; break;
                case "receiver": type = Type.Receiver; break;
                case "organization": type = Type.Organization; break;
                case "consumer": type = Type.Consumer; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(FeePayerType.Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.NA: typeString = "na"; break;
                case Type.Sender: typeString = "sender"; break;
                case Type.Receiver: typeString = "receiver"; break;
                case Type.Organization: typeString = "organization"; break;
                case Type.Consumer: typeString = "consumer"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }
    }
}
