using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class PromoCodeStatus
    {
        public enum Status
        {
            NA = -1,
            Active = 0,
            Inactive = 1,
            Pending = 2,
            Suspended = 3,
            Expired = 4,
            Used = 5,
            Unused = 6,
            Inprogress = 7,
            Open = 8,
            Close = 9
        }

        public static Status StringToStatus(string statusString)
        {
            Status status = Status.NA;

            string lowerCase = FormatValue.Replace(statusString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "active": status = Status.Active; break;
                case "inactive": status = Status.Inactive; break;
                case "pending": status = Status.Pending; break;
                case "suspended": status = Status.Suspended; break;
                case "expired": status = Status.Expired; break;
                case "used": status = Status.Used; break;
                case "unused": status = Status.Unused; break;
                case "inprogress": status = Status.Inprogress; break;
                case "open": status = Status.Open; break;
                case "close": status = Status.Close; break;
                default: status = Status.NA; break;
            }

            return status;
        }

        public static string StatusToString(Status status)
        {
            string statusString = "na";

            switch (status)
            {
                case Status.Active: statusString = "active"; break;
                case Status.Inactive: statusString = "inactive"; break;
                case Status.Pending: statusString = "pending"; break;
                case Status.Suspended: statusString = "suspended"; break;
                case Status.Expired: statusString = "expired"; break;
                case Status.Used: statusString = "used"; break;
                case Status.Unused: statusString = "unused"; break;
                case Status.Inprogress: statusString = "inprogress"; break;
                case Status.Open: statusString = "open"; break;
                case Status.Close: statusString = "close"; break;
                default: statusString = "na"; break;
            }

            return statusString;
        }
    }
}
