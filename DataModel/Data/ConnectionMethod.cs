using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class ConnectionMethod
    {
        public enum Method
        {
            NA = -1,
            Http = 0,
            FullNode=1
        }

        public static Method StringToMethod(string methodString)
        {
            Method type = Method.NA;

            string lowerCase = FormatValue.Replace(methodString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "http": type = Method.Http; break;
                case "fullnode": type = Method.FullNode; break;
                default: type = Method.NA; break;
            }

            return type;
        }

        public static string MethodToString(ConnectionMethod.Method method)
        {
            string methodString = "na";

            switch (method)
            {
                case Method.Http: methodString = "http"; break;
                case Method.FullNode: methodString = "fullnode"; break;
                default: methodString = "na"; break;
            }

            return methodString;
        }

        public static string MethodToFriendlyString(ConnectionMethod.Method method)
        {
            string methodString = "na";

            switch (method)
            {
                case Method.Http: methodString = "Http"; break;
                case Method.FullNode: methodString = "FullNode"; break;
                default: methodString = "NA"; break;
            }

            return methodString;
        }
    }
}
