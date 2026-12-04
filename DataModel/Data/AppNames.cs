using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ScanPay.DataModel.Model.ProcessorType;

namespace ScanPay.DataModel.Model
{
    public class AppNames
    {
        public enum Name
        {
            NA = -1,
            ScanPay = 0,
            GiveAnywhere = 2,
            WeedPay = 3,
            ScanAndGo = 4
        }

        public static Name StringToName(string nameString)
        {

            Name name = Name.NA;

            string lowerCase = nameString.ToLower().Trim();
switch (lowerCase)
            {
                case "na": name = Name.NA; break;
                case "spay": name = Name.ScanPay; break;
                case "scanpay": name = Name.ScanPay; break;
                case "gany": name = Name.GiveAnywhere; break;
                case "sngo": name = Name.ScanAndGo; break;
                case "wpay": name = Name.WeedPay; break;
                default: name = Name.NA; break;
            }

            return name;
        }

        public static string NameToString(Name name)
        {
            string nameString = "na";
            switch (name)
            {
                case Name.NA: nameString = "na"; break;
                case Name.ScanPay: nameString = "spay"; break;
                case Name.ScanAndGo: nameString = "sngo"; break;
                case Name.WeedPay: nameString = "wpay"; break;
                case Name.GiveAnywhere: nameString = "gany"; break;
                default: nameString = "na"; break;
            }

            return nameString;
        }

        public static string ToFriendlyString(string appCode)
        {
            string friendlyString = "ScanPay";

            switch (appCode)
            {
                case "spay": friendlyString = "Stripe"; break;
                case "wpay": friendlyString = "WeedPay"; break;
                case "gany": friendlyString = "GiveAnywhere"; break;
                case "sngo": friendlyString = "Scan=N-Go"; break;
                default: friendlyString = "ScanPay"; break;
            }

            return friendlyString;
        }
    }
}
