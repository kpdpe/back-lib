using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class DonorGroupType
    {
        public enum Type
        {
            NA = -1,
            All = 0,
            Managed = 1,
            Segmented = 2
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "all": type = Type.All; break;
                case "managed": type = Type.Managed; break;
                case "segemented": type = Type.Segmented; break;
                case "na": type = Type.NA; break;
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
                case Type.All: typeString = "all"; break;
                case Type.Managed: typeString = "managed"; break;
                case Type.Segmented: typeString = "segmented"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }
    }
}
