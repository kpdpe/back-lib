using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class AccountStatus
    {
        public enum Status
        {
            NA = -1,
            Activated=0,
            Suspended=1,
            Verified=2,
            Closed=3,
            Unconfirmed=4,
            Confirmed=5,
            Archived=6, 
            Compromised=7,
            Unknown=8,
            ResetRequired=9,
            ForceChangePassword=10,
            Onboarding = 11,
            Onboarded =12,
            Created = 13,
            Imported = 14
        }

        public static Status StringToStatus(string statusString)
        {
            Status status = Status.Activated;

            // convert to lowercase and replace empty space to underscore to handle friendly name 
            string lowerCase = FormatValue.Replace(statusString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "na": status = Status.NA; break;
                case "activated": status = Status.Activated; break;
                case "suspended": status = Status.Suspended; break;
                case "verified": status = Status.Verified; break;
                case "closed": status = Status.Verified; break;
                case "unconfirmed": status = Status.Unconfirmed; break;
                case "confirmed": status = Status.Confirmed; break;
                case "archived": status = Status.Archived; break;
                case "compromised": status = Status.Compromised; break;
                case "unknown": status = Status.Unknown; break;
                case "reset_required": status = Status.ResetRequired; break;
                case "force_change_password": status = Status.ForceChangePassword; break;
                case "onboarding": status = Status.Onboarding; break;
                case "onboarded": status = Status.Onboarded; break;
                case "created": status = Status.Created; break;
                case "imported": status = Status.Imported; break;
                default: status = Status.NA; break;
            }

            return status;
        }

        public static string StatusToString(AccountStatus.Status accountStatus)
        {
            string statusString = "na";

            switch (accountStatus)
            {
                case Status.Activated: statusString = "activated"; break;
                case Status.Suspended: statusString = "suspended"; break;
                case Status.Verified: statusString = "verified"; break;
                case Status.Closed: statusString = "closed"; break;
                case Status.Unconfirmed: statusString = "unconfirmed";  break;
                case Status.Confirmed: statusString = "confirmed";  break;
                case Status.Archived: statusString = "archived";  break;
                case Status.Compromised: statusString = "compromised";  break;
                case Status.Unknown: statusString = "unknown";  break;
                case Status.ResetRequired: statusString = "reset_required"; break;
                case Status.ForceChangePassword: statusString = "force_change_password"; break;
                case Status.Onboarding: statusString = "onboarding"; break;
                case Status.Onboarded: statusString = "onboarded"; break;
                case Status.Created: statusString = "created"; break;
                case Status.Imported: statusString = "imported"; break;
                default: statusString = "na"; break;
            }

            return statusString;
        }
    }
}
