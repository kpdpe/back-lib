using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class PersonalizationType
    {
        public enum Type
        {
            Team = 1,
            Campaign = 2,
            Organization = 3
        }

        public static Type StringToType(string type)
        {
            Type personalizeType = Type.Campaign;

            string lowerCase = FormatValue.Replace(type.ToLower().Trim(), ' ', '_');
            switch (lowerCase)
            {
                case "team": personalizeType = Type.Team; break;
                case "campaign": personalizeType = Type.Campaign; break;
                case "organization": personalizeType = Type.Organization; break;
                default: personalizeType = Type.Campaign; break;
            }

            return personalizeType;
        }

        public static string TypeToString(Type personalizeType)
        {
            string typeString = "campaign";

            switch (personalizeType)
            {
                case Type.Team: typeString = "team"; break;
                case Type.Campaign: typeString = "campaign"; break;
                case Type.Organization: typeString = "organization"; break;
                default: typeString = "campaign"; break;
            }

            return typeString;
        }
    }
}
