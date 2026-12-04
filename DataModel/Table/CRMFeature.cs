using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class CRMFeature
    {
        public enum Type
        {
            Basic = 0,
            Full = 1
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.Basic;

            string lowerCase = FormatValue.Replace(typeString.ToLower(), ' ', '_');
            switch (lowerCase)
            {
                case "basic": type = Type.Basic; break;
                case "full": type = Type.Full; break;
                default: type = Type.Basic; break;
            }

            return type;
        }

        public static string TypeToString(CRMFeature.Type type)
        {
            string typeString = "basic";

            switch (type)
            {
                case Type.Basic: typeString = "basic"; break;
                case Type.Full: typeString = "full"; break;
                default: typeString = "basic"; break;
            }

            return typeString;
        }
    }
}
