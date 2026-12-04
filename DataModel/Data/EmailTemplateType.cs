using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class EmailTemplateType
    {
        public enum Type
        {
            NA = -1,
            Default = 0,
            Custom = 1,
            Flyer = 2,
            Marketing = 3,
            Outreach = 4,
        }

        public static Type StringToType(string typeString)
        {
            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
            switch (lowerCase)
            {
                case "na": type = Type.NA; break;
                case "default": type = Type.Default; break;
                case "custom": type = Type.Custom; break;
                case "flyer": type = Type.Flyer; break;
                case "marketing": type = Type.Marketing; break;
                case "outreach": type = Type.Outreach; break;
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
                case Type.Default: typeString = "default"; break;
                case Type.Custom: typeString = "custom"; break;
                case Type.Flyer: typeString = "flyer"; break;
                case Type.Marketing: typeString = "marketing"; break;
                case Type.Outreach: typeString = "outreach"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }
    }
}
