using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{ 
    public class CardBrand
    {
        public enum Brand
        {
            Unknown = 0,
            Amex = 1,
            Diners = 2,
            Discover = 3,
            JCB = 4,
            MasterCard = 5,
            UnionPay = 6,
            Visa = 7,
            Intl = 8
        }

        public static Brand StringToBrand(string brandString)
        {

            Brand brand = Brand.Unknown;

            string lowerCase = FormatValue.Replace(brandString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "unknow": brand = Brand.Unknown; break;
                case "amex": brand = Brand.Amex; break;
                case "diners": brand = Brand.Diners; break;
                case "discover": brand = Brand.Discover; break;
                case "jcb": brand = Brand.JCB; break;
                case "mastercard": brand = Brand.MasterCard; break;
                case "unionpay": brand = Brand.UnionPay; break;
                case "visa": brand = Brand.Visa; break;
                case "intl": brand = Brand.Intl; break;
                default: brand = Brand.Unknown; break;
            }

            return brand;
        }

        public static string BrandToString(Brand brand)
        {
            string brandString = "unknown";

            switch (brand)
            {
                case Brand.Unknown: brandString = "unknown"; break;
                case Brand.Amex: brandString = "amex"; break;
                case Brand.Diners: brandString = "diners"; break;
                case Brand.Discover: brandString = "discover"; break;
                case Brand.JCB: brandString = "jcb"; break;
                case Brand.MasterCard: brandString = "mastercard"; break;
                case Brand.UnionPay: brandString = "unionpay"; break;
                case Brand.Visa: brandString = "visa"; break;
                case Brand.Intl: brandString = "intl"; break;
                default: brandString = "unknown"; break;
            }

            return brandString;
        }
    }
}
