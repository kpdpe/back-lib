using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ButtonLabelType
    {
        public enum Type
        {
            NA = -1,
            Give = 0,
            Donate = 1,
            Pay = 2
        }

        public static Type StringToType(string type)
        {
            Type buttonType = Type.NA;

            string lowerCase = FormatValue.Replace(type.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "give": buttonType = Type.Give; break;
                case "donate": buttonType = Type.Donate; break;
                case "pay": buttonType = Type.Pay; break;
                default: buttonType = Type.NA; break;
            }

            return buttonType;
        }

        public static string TypeToString(Type buttonType)
        {
            string typeString = "na";

            switch (buttonType)
            {
                case Type.Give: typeString = "give"; break;
                case Type.Donate: typeString = "donate"; break;
                case Type.Pay: typeString = "Pay"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }
    }
}
