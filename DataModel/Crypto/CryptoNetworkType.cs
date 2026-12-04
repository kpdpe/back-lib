using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class CryptoNetworkType
    {
        public enum Type
        {
            NA=-1,
            Main=0,
            TestNet=1,
            RegTest=2
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower(), ' ', '_');
            switch (lowerCase)
            {
                case "na": type = Type.NA; break;
                case "main": type = Type.Main; break;
                case "testnet": type = Type.TestNet; break;
                case "regtest": type = Type.RegTest; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(CryptoNetworkType.Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.NA: typeString = "na"; break;
                case Type.Main: typeString = "main"; break;
                case Type.TestNet: typeString = "testnet"; break;
                case Type.RegTest: typeString = "regtest"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }
    }
}
