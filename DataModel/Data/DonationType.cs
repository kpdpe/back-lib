using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class DonationType
    {
        public enum Type
        {
            All = 0,
            Onetime = 1,
            Recurring = 2,
            Pledge = 3
        }

        public static Type StringToType(string type)
        {
            Type donationType = Type.All;

            string lowerCase = FormatValue.Replace(type.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "all": donationType = Type.All; break;
                case "onetime": donationType = Type.Onetime; break;
                case "recurring": donationType = Type.Recurring; break;
                case "pledge": donationType = Type.Pledge; break;
                default: donationType = Type.All; break;
            }

            return donationType;
        }

        public static string TypeToString(Type donationType)
        {
            string donationString = "all";

            switch (donationType)
            {
                case Type.All: donationString = "all"; break;
                case Type.Onetime: donationString = "onetime"; break;
                case Type.Recurring: donationString = "recurring"; break;
                case Type.Pledge: donationString = "pledge"; break;
                default: donationString = "all"; break;
            }

            return donationString;
        }

        public static string TypeToFriendlyString(Type donationType)
        {
            string donationString = "All";

            switch (donationType)
            {
                case Type.All: donationString = "All"; break;
                case Type.Onetime: donationString = "Onetime"; break;
                case Type.Recurring: donationString = "Recurring"; break;
                case Type.Pledge: donationString = "Pledge"; break;
                default: donationString = "All"; break;
            }

            return donationString;
        }
    }
}
