using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class CommunityType
    {
        public enum Type
        {
            NA = -1,
            Platform = 0,
            Organization = 1,
            Individual = 2, 
            Community = 3
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "na": type = Type.NA; break;
                case "individual": type = Type.Individual; break;
                case "community": type = Type.Community; break;
                case "organization": type = Type.Organization; break;
                case "platform": type = Type.Platform; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.NA: typeString = "na"; break;
                case Type.Individual: typeString = "individual"; break;
                case Type.Organization: typeString = "organization"; break;
                case Type.Community: typeString = "community"; break;
                case Type.Platform: typeString = "platform"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }
    }
}
