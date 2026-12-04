using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class AddOnType
    {
        public enum Type
        {
            Flat = 0,
            Tiered = 1,
            Metered = 2,
            Seatbased = 3
        }

        public static Type StringToType(string type)
        {
            Type addOnType = Type.Flat;

            string lowerCase = FormatValue.Replace(type.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "flat": addOnType = Type.Flat; break;
                case "tiered": addOnType = Type.Tiered; break;
                case "metered": addOnType = Type.Metered; break;
                case "seatbased": addOnType = Type.Seatbased; break;
                default: addOnType = Type.Flat; break;
            }

            return addOnType;
        }

        public static string TypeToString(Type addOnType)
        {
            string typeString = "flat";

            switch (addOnType)
            {
                case Type.Flat: typeString = "flat"; break;
                case Type.Tiered: typeString = "tiered"; break;
                case Type.Metered: typeString = "metered"; break;
                case Type.Seatbased: typeString = "seatbased"; break;
                default: addOnType = Type.Flat; break;
            }

            return typeString;
        }

        public static string TypeToFriendlyString(Type addOnType)
        {
            string typeString = "";

            switch (addOnType)
            {
                case Type.Flat: typeString = "Flat"; break;
                case Type.Tiered: typeString = "Tiered"; break;
                case Type.Metered: typeString = "Metered"; break;
                case Type.Seatbased: typeString = "Seatbased"; break;
                default: addOnType = Type.Flat; break;
            }

            return typeString;
        }
    }
}
