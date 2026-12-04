using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Utility.Model
{
    public class CacheOpType
    {
        public enum Type
        {
            NA = -1,
            Get = 0,
            Add = 1,
            Delete = 2,
            Update = 3,
            Flush = 4
        }

        public static Type StringToType(string typeString)
        {
            Type type = Type.NA;

            // convert to lowercase and replace empty space to underscore to handle friendly name 
            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "na": type = Type.NA; break;
                case "get": type = Type.Get; break;
                case "add": type = Type.Add; break;
                case "delete": type = Type.Delete; break;
                case "update": type = Type.Update; break;
                case "flush": type = Type.Flush; break;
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
                case Type.Get: typeString = "get"; break;
                case Type.Add: typeString = "add"; break;
                case Type.Delete: typeString = "delete"; break;
                case Type.Update: typeString = "update"; break;
                case Type.Flush: typeString = "flush"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }
    }
}