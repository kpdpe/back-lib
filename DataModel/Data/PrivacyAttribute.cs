using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class PrivacyAttribute
    {
        public enum Attribute
        {
            Private = 1,
            Public = 2
        }

        public static Attribute StringToAttribute(string attributeString)
        {

            Attribute attribute = Attribute.Private;

            string lowerCase = FormatValue.Replace(attributeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "private": attribute = Attribute.Private; break;
                case "public": attribute = Attribute.Public; break;
                default:
                    attribute = Attribute.Private; break;
            }

            return attribute;
        }

        public static string AttributeToString(Attribute attribute)
        {
            string attributeString = "private";

            switch (attribute)
            {
                case Attribute.Private: attributeString = "private"; break;
                case Attribute.Public: attributeString = "public"; break;
                default: attributeString = "private"; break;
            }

            return attributeString;
        }
    }
}
