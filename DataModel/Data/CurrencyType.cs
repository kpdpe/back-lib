using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class CurrencyType
    {
        public enum Type
        {
            NA=-1,
            USD=0,
            PHP=1,
            RWF=2,
            VND=3,
            CAD=4,
            INR=5
        }

        public static Type StringToType(string typeString)
        {
            Type type = Type.NA;

            switch (typeString)
            {
                case "NA": type = Type.NA; break;
                case "USD": type = Type.USD; break;
                case "PHP": type = Type.PHP; break;
                case "RWF": type = Type.RWF; break;
                case "VND": type = Type.VND; break;
                case "CAD": type = Type.CAD; break;
                case "INR": type = Type.INR; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(CurrencyType.Type type)
        {
            string typeString = "NA";

            switch (type)
            {
                case Type.USD: typeString = "USD"; break;
                case Type.PHP: typeString = "PHP"; break;
                case Type.RWF: typeString = "RWF"; break;
                case Type.VND: typeString = "VND"; break;
                case Type.CAD: typeString = "CAD"; break;
                case Type.INR: typeString = "INR"; break;
                default: typeString = "NA"; break;
            }

            return typeString;
        }
    }
}
