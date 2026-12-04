using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class EmailSuppressionType
    {
        public enum Type
        {
            SES = 1,
            USER = 2,
            Admin = 3
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.SES;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "ses": type = Type.SES; break;
                case "user": type = Type.USER; break;
                case "admin": type = Type.Admin; break;
                default: type = Type.SES; break;
            }

            return type;
        }

        public static string TypeToString(Type type)
        {
            string typeString = "ses";

            switch (type)
            {
                case Type.SES: typeString = "ses"; break;
                case Type.USER: typeString = "user"; break;
                case Type.Admin: typeString = "user"; break;
                default: typeString = "ses"; break;
            }

            return typeString;
        }
    }
}
