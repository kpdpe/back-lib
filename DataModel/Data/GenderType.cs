using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class GenderType
    {
        public enum Type
        {
            Male = 1,
            Female = 2, 
            Other = 3
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.Male;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "male": type = Type.Male; break;
                case "female": type = Type.Female; break;
                case "other": type = Type.Other; break;
                default: type = Type.Male; break;
            }

            return type;
        }

        public static string TypeToString(Type type)
        {
            string typeString = "male";

            switch (type)
            {
                case Type.Male: typeString = "male"; break;
                case Type.Female: typeString = "female"; break;
                case Type.Other: typeString = "other"; break;
                default: typeString = "male"; break;
            }

            return typeString;
        }
    }
}
