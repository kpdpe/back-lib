using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class DonorType
    {
        public enum Type
        {
            NA = -1,
            Individual = 1,
            Corporation = 2,
            Foundation = 3,
            Government = 4,
            Prospect = 5,
            Partner = 6
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "na": type = Type.NA; break;
                case "individual": type = Type.Individual; break;
                case "corporation": type = Type.Corporation; break;
                case "foundation": type = Type.Foundation; break;
                case "Government": type = Type.Government; break;
                case "prospect": type = Type.Prospect; break;
                case "partner": type = Type.Partner; break;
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
                case Type.Corporation: typeString = "corporation"; break;
                case Type.Foundation: typeString = "foundation"; break;
                case Type.Government: typeString = "foundation"; break;
                case Type.Prospect: typeString = "prospect"; break;
                case Type.Partner: typeString = "partner"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }
    }
}
