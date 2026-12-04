using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ReportingFeature
    {
        public enum Type
        {
            Limited = 0,
            Basic = 1,
            Advance = 2
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.Basic;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "basic": type = Type.Basic; break;
                case "limited": type = Type.Limited; break;
                case "advance": type = Type.Advance; break;
                default: type = Type.Limited; break;
            }

            return type;
        }

        public static string TypeToString(ReportingFeature.Type type)
        {
            string typeString = "limited";

            switch (type)
            {
                case Type.Basic: typeString = "basic"; break;
                case Type.Limited: typeString = "limited"; break;
                case Type.Advance: typeString = "advance"; break;
                 default: typeString = "limited"; break;
            }

            return typeString;
        }
    }
}
