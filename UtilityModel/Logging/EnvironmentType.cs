using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model
{
    public class EnvironmentType
    {
        public enum Type
        {
            Development = 1,
            QA = 2,
            Stage = 3,
            Production = 4
        }

        public static string AliasToEnvironment(string alias)
        {
            string environment = "";

            if (FormatValue.EmptyValue(alias))
            {
                environment = "production";
            }
            else
            {
                switch (alias)
                {
                    case "prod":
                        environment = "production";
                        break;

                    case "stg":
                        environment = "stage";
                        break;

                    case "qa":
                        environment = "qa";
                        break;

                    case "dev":
                        environment = "development";
                        break;

                    default:
                        environment = "production";
                        break;
                }
            }

            return environment;
        }

        public static Type StringToType(string type)
        {
            Type environmentType = Type.Production;

            switch (type)
            {
                case "production": environmentType = Type.Production; break;
                case "stage": environmentType = Type.Stage; break;
                case "qa": environmentType = Type.QA; break;
                case "development": environmentType = Type.Development; break;
                default: environmentType = Type.Production; break;
            }

            return environmentType;
        }

        public static string TypeToString(EnvironmentType.Type environmentType)
        {
            string typeString = "production";

            switch (environmentType)
            {
                case Type.Development: typeString = "development"; break;
                case Type.QA: typeString = "qa"; break;
                case Type.Stage: typeString = "stage"; break;
                case Type.Production: typeString = "production"; break;
                default: typeString = "production"; break;
            }

            return typeString;
        }
    }
}
