using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ContactMethod
    {
        public enum Method
        {
            Email = 1,
            Phone = 2,
            Mail = 3
        }

        public static Method StringToMethod(string method)
        {
            Method contactMethod = Method.Email;

            string lowerCase = FormatValue.Replace(method.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "email": contactMethod = Method.Email; break;
                case "phone": contactMethod = Method.Phone; break;
                case "mail": contactMethod = Method.Mail; break;
                default: contactMethod = Method.Email; break;
            }

            return contactMethod;
        }

        public static string MethodToString(Method method)
        {
            string methodString = "email";

            switch (method)
            {
                case Method.Email: methodString = "email"; break;
                case Method.Phone: methodString = "phone"; break;
                case Method.Mail: methodString = "mail"; break;
                default: methodString = "email"; break;
            }

            return methodString;
        }
    }
}
