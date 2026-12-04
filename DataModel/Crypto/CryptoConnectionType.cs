using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class CryptoConnectionType
    {
        public enum Type
        {
            NA=-1,
            FullNode=0,
            Http=1
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower(), ' ', '_');
            switch (lowerCase)
            {
                case "NA": type = Type.NA; break;
                case "Http": type = Type.Http; break;
                case "FullNode": type = Type.FullNode; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(CryptoConnectionType.Type type)
        {
            string typeString = "NA";

            switch (type)
            {
                case Type.NA: typeString = "NA"; break;
                case Type.Http: typeString = "Http"; break;
                case Type.FullNode: typeString = "FullNode"; break;
                default: typeString = "NA"; break;
            }

            return typeString;
        }
    }
}
