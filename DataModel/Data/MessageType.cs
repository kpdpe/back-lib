using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class MessageType
    {
        public enum Type
        {
            NA = -1,
            Text = 0,
            Html = 1
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "na": type = Type.NA; break;
                case "text": type = Type.Text; break;
                case "html": type = Type.Html; break;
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
                case Type.Text: typeString = "text"; break;
                case Type.Html: typeString = "html"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }
    }
}
