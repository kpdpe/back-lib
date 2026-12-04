using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model
{
    public class RunwayType
    {
        public enum Type
        {
            NA = -1,
            Store = 0,
            Prod = 1,
            Stage = 2,
            QA = 3,
            Development = 4,
            Demo = 5,
            Sandbox = 6,
            Dev = 7
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.NA;

            string lowerCase = typeString.ToLower().Trim();
            switch (lowerCase)
            {
                case "na": type = Type.NA; break;
                case "store": type = Type.Store; break;
                case "prod": type = Type.Prod; break;
                case "stage": type = Type.Stage; break;
                case "qa": type = Type.QA; break;
                case "development": type = Type.Development; break;
                case "demo": type = Type.Demo; break;
                case "dev": type = Type.Dev; break;
                case "sandbox": type = Type.Sandbox; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(RunwayType.Type type)
        {
            string typeString = "na";
            switch (type)
            {
                case Type.NA: typeString = "na"; break;
                case Type.Store: typeString = "store"; break;
                case Type.Prod: typeString = "prod"; break;
                case Type.Stage: typeString = "stage"; break;
                case Type.QA: typeString = "qa"; break;
                case Type.Development: typeString = "development"; break;
                case Type.Demo: typeString = "demo"; break;
                case Type.Dev: typeString = "dev"; break;
                case Type.Sandbox: typeString = "sandbox"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }

        public static List<string> AvailableRunwayTypes()
        {
            return new List<string>()
            {
                { "store" },
                { "production" },
                { "stage" },
                { "qa" },
                { "development" },
                { "demo" },
            };
        }
    }
}
