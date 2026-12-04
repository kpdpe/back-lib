using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class DocumentType
    {
        public enum Type
        {
            NA=-1,
            Receipt=0,
            Transaction=1,
            Poster=2,
            Flyer =3,
        }

        public static Type StringToType(string typeString)
        {
            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "receipt": type = Type.Receipt; break;
                case "transaction": type = Type.Transaction; break;
                case "poster": type = Type.Poster; break;
                case "flyer": type = Type.Flyer; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.Receipt: typeString = "receipt"; break;
                case Type.Transaction: typeString = "transaction"; break;
                case Type.Poster: typeString = "poster"; break;
                case Type.Flyer: typeString = "flyer"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }

        public static string TypeToFriendlyString(Type type)
        {
            string typeString = "NA";

            switch (type)
            {
                case Type.Receipt: typeString = "Receipt"; break;
                case Type.Transaction: typeString = "Transaction"; break;
                case Type.Poster: typeString = "Poster"; break;
                case Type.Flyer: typeString = "Flyer"; break;
                default: typeString = "NA"; break;
            }

            return typeString;
        }
    }
}
