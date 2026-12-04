using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class FromEmail
    {
        public enum Name
        {
            NA = 0,

            ThankyouDonate = 1,
            WelcomeSignUp = 2,
            NoReply = 3
        }
        public static Name StringToName(string nameString)
        {
            Name name = Name.NA;

            switch (nameString)
            {
                case "na": name = Name.NA; break;
                case "no-reply-thankyou@gogiveanywhere.com": name = Name.ThankyouDonate; break;
                case "no-reply-welcome@gogiveanywhere.com": name = Name.WelcomeSignUp; break;
                case "no-reply@gogiveanywhere.com": name = Name.NoReply; break;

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
                case Name.ThankyouDonate: nameString = "no-reply-thankyou@gogiveanywhere.com"; break;
                case Name.WelcomeSignUp: nameString = "no-reply-welcome@gogiveanywhere.com"; break;
                case Name.NoReply: nameString = "no-reply@gogiveanywhere.com"; break;
                default: break;
            }

            return nameString;
        }
    }
}
