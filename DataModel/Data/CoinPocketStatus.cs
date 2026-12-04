using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class CoinPocketStatus
    {
        public enum Status
        {
            NA = -1,
            Active = 0,
            Inactive = 1,
            Removed = 2,
            Added = 3,
            Locked = 4
        }

        public static Status StringToStatus(string statusString)
        {
            Status status = Status.Active;

            string lowerCase = FormatValue.Replace(statusString.ToLower(), ' ', '_');
            switch (lowerCase)
            {
                case "na": status = Status.NA; break;
                case "active": status = Status.Active; break;
                case "inactive": status = Status.Inactive; break;
                case "removed": status = Status.Removed; break;
                case "added": status = Status.Added; break;
                case "locked": status = Status.Locked; break;
                default: status = Status.NA; break;
            }

            return status;
        }

        public static string StatusToString(CoinPocketStatus.Status cardStatus)
        {
            string statusString = "na";

            switch (cardStatus)
            {
                case Status.Active: statusString = "active"; break;
                case Status.Inactive: statusString = "inactive"; break;
                case Status.Removed: statusString = "removed"; break;
                case Status.Added: statusString = "added"; break;
                case Status.Locked: statusString = "locked"; break;
                default: statusString = "na"; break;
            }

            return statusString;
        }
    }
}
