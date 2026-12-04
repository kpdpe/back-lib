using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class SizeType
    {
        public enum Type
        {
            Small = 0,
            Medium = 1,
            Large = 2
        }

        public static Type StringToType(string typeString)
        {
            Type type = Type.Small;
            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "small": type = Type.Small; break;
                case "medium": type = Type.Medium; break;
                case "large": type = Type.Large; break;
                default: type = Type.Small; break;
            }

            return type;
        }

        public static string TypeToString(SizeType.Type type)
        {
            string typeString = "na";
            switch (type)
            {
                case Type.Small: typeString = "small"; break;
                case Type.Medium: typeString = "medium"; break;
                case Type.Large: typeString = "large"; break;
                default: typeString = "small"; break;
            }

            return typeString;
        }
    }
}
