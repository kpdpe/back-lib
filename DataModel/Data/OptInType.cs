using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class OptInType
    {
        public enum Type
        {
            NA = -1,
            Email = 0,
            Mail = 1,
            Phone = 2,
            Text  = 3,
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "na": type = Type.NA; break;
                case "email": type = Type.Email; break;
                case "mail": type = Type.Mail; break;
                case "phone": type = Type.Phone; break;
                case "text": type = Type.Text; break;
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
                case Type.Email: typeString = "email"; break;
                case Type.Mail: typeString = "mail"; break;
                case Type.Phone: typeString = "phone"; break;
                case Type.Text: typeString = "text"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }
    }
}
