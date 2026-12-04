using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class UpdateMethods
    {
        public enum Method
        {
            NA = -1,
            Email = 1,
            SMS = 2,
            Web = 3
        }

        public static Method StringToMethod(string method)
        {
            Method updateMethod = Method.NA;

            string lowerCase = FormatValue.Replace(method.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "email": updateMethod = Method.Email; break;
                case "sms": updateMethod = Method.SMS; break;
                case "web": updateMethod = Method.Web; break;
                default: updateMethod = Method.NA; break;
            }

            return updateMethod;
        }

        public static string MethodToString(Method method)
        {
            string methodString = "na";
            switch (method)
            {
                case Method.Email: methodString = "email"; break;
                case Method.SMS: methodString = "sms"; break;
                case Method.Web: methodString = "web"; break;
                default: methodString = "na"; break;
            }

            return methodString;
        }
    }
}
