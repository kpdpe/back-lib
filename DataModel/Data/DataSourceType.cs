using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class DataSourceType
    {
        public enum Type
        {
            NA = -1,
            Athena = 0,
            DynamoDb = 1,
            RDS = 2,
            MySql = 3,
            MongolDb = 4,
            Cassandra = 5,
            SqlServer = 6,
            Oracle = 7,
            Postgres = 8
        }

        public static Type StringToType(string type)
        {
            Type sourceType = Type.NA;

            string lowerCase = FormatValue.Replace(type.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "athena": sourceType = Type.Athena; break;
                case "dynamodb": sourceType = Type.DynamoDb; break;
                case "rds": sourceType = Type.RDS; break;
                case "mysql": sourceType = Type.MySql; break;
                case "mongoldb": sourceType = Type.MongolDb; break;
                case "cassandra": sourceType = Type.Cassandra; break;
                case "sqlserver": sourceType = Type.SqlServer; break;
                case "oracle": sourceType = Type.Oracle; break;
                case "postgres": sourceType = Type.Postgres; break;
                default: sourceType = Type.NA; break;
            }

            return sourceType;
        }

        public static string TypeToString(DataSourceType.Type sourceType)
        {
            string typeString = "na";

            switch (sourceType)
            {
                case Type.Athena: typeString = "athena"; break;
                case Type.DynamoDb: typeString = "dynamodb"; break;
                case Type.RDS: typeString = "rds"; break;
                case Type.MySql: typeString = "mysql"; break;
                case Type.MongolDb: typeString = "mongoldb"; break;
                case Type.Cassandra: typeString = "cassandra"; break;
                case Type.SqlServer: typeString = "sqlserver"; break;
                case Type.Oracle: typeString = "oracle"; break;
                case Type.Postgres: typeString = "postgres"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }
    }
}
