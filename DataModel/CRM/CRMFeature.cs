using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class CRMFeature
    {
        public enum Type
        {
            Basic = 0,
            Full = 1,
            Lite = 2,
            Essential = 3,
            Premium = 4,
            Professional = 5,
            Limited = 6,
            Starter
                ,
            Growth = 8,
            Engage = 9,
            Impact = 10,
            Beyond = 11
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.Basic;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "basic": type = Type.Basic; break;
                case "full": type = Type.Full; break;
                case "lite": type = Type.Lite; break;
                case "essential": type = Type.Essential; break;
                case "premium": type = Type.Premium; break;
                case "professional": type = Type.Professional; break;
                case "limited": type = Type.Limited; break;
                case "starter": type = Type.Starter; break;
                case "growth": type = Type.Growth; break;
                case "engage": type = Type.Engage; break;
                case "impact": type = Type.Impact; break;
                case "beyond": type = Type.Beyond; break;
                default: type = Type.Basic; break;
            }

            return type;
        }

        public static string TypeToString(Type type)
        {
            string typeString = "basic";

            switch (type)
            {
                case Type.Basic: typeString = "basic"; break;
                case Type.Full: typeString = "full"; break;
                case Type.Lite: typeString = "lite"; break;
                case Type.Essential: typeString = "essential"; break;
                case Type.Premium: typeString = "premium"; break;
                case Type.Professional: typeString = "professional"; break;
                case Type.Limited: typeString = "limited"; break;
                case Type.Starter: typeString = "starter"; break;
                case Type.Growth: typeString = "growth"; break;
                case Type.Engage: typeString = "engage"; break;
                case Type.Impact: typeString = "impact"; break;
                case Type.Beyond: typeString = "beyond"; break;
                default: typeString = "basic"; break;
            }

            return typeString;
        }
    }
}
