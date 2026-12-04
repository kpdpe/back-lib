using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class CountryCode
    {
        public enum Type
        {
            NA=-1,
            US=0,
            India=1,
            Philippine=2,
            Vietnam=3,
            Rwanda=4,
            Canada=5
        }

        public static Type CodeToType(string typeString)
        {
            Type type = Type.NA;

            string lowerCase = typeString.ToLower().Trim();
switch (lowerCase)
            {
                case "na": type = Type.NA; break;
                case "us": type = Type.US; break;
                case "in": type = Type.India; break;
                case "ph": type = Type.Philippine; break;
                case "vn": type = Type.Vietnam; break;
                case "ca": type = Type.Canada; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToCode(CountryCode.Type type)
        {
            string code = "na";

            switch (type)
            {
                case Type.NA: code = "na"; break;
                case Type.US: code = "us"; break;
                case Type.India: code = "in"; break;
                case Type.Philippine: code = "ph"; break;
                case Type.Vietnam: code = "vn"; break;
                case Type.Canada: code = "ca"; break;
                default: code = "na"; break;
            }

            return code;
        }
    }
}
