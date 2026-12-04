using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class VerificationCodeType
    {
        public enum Type
        {
            SignUp = 0,
            ForgetPassword = 1,
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.SignUp;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "signup": type = Type.SignUp; break;
                case "forgetpassword": type = Type.ForgetPassword; break;
                default: type = Type.SignUp; break;
            }

            return type;
        }

        public static string TypeToString(Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.SignUp: typeString = "signup"; break;
                case Type.ForgetPassword: typeString = "forgetpassword"; break;
                default: typeString = "signup"; break;
            }

            return typeString;
        }
    }
}
