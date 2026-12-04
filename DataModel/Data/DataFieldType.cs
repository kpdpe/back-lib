using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class DataFieldType
    {
        public enum Type
        {
            Text = 0,
            Date = 1,   // always UTC
            Bool = 2,
            Phone = 3,
            Email = 4,
            Numeric = 5,
            PromotionCode = 6,
            List = 7,
            Time = 8
        }

        public static Type StringToType(string typeString)
        {
            Type type = Type.Text;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "text": type = Type.Text; break;
                case "date": type = Type.Date; break;
                case "bool": type = Type.Bool; break;
                case "phone": type = Type.Phone; break;
                case "email": type = Type.Email; break;
                case "numeric": type = Type.Numeric; break;
                case "promo": type = Type.PromotionCode; break;
                case "list": type = Type.List; break;
                case "time": type = Type.Time; break;
                default: type = Type.Text; break;
            }

            return type;
        }

        public static string TypeToString(Type type)
        {
            string typeString = "text";

            switch (type)
            {
                case Type.Text: typeString = "text"; break;
                case Type.Date: typeString = "date"; break;
                case Type.Bool: typeString = "bool"; break;
                case Type.Phone: typeString = "phone"; break;
                case Type.Email: typeString = "email"; break;
                case Type.Numeric: typeString = "numeric"; break;
                case Type.PromotionCode: typeString = "promo"; break;
                case Type.List: typeString = "list"; break;
                case Type.Time: typeString = "time"; break;
                default: typeString = "text"; break;
            }

            return typeString;
        }
    }
}
