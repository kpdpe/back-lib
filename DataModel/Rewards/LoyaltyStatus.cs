using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class LoyaltyStatus
    {
        public enum Status
        {
            NA=-1,
            Active=0,
            Inactive=1,
            Pending=2,
            Suspended=3,
            Expired=4,
            SingleUse=5,
            MultipleUse=6,
            Used=7
        }

        public static Status StringToStatus(string statusString)
        {
            Status status = Status.Active;

            string lowerCase = FormatValue.Replace(statusString.ToLower(), ' ', '_');
            switch (lowerCase)
            {
                case "active": status = Status.Active; break;
                case "inactive": status = Status.Inactive; break;
                case "pending": status = Status.Pending; break;
                case "suspended": status = Status.Suspended; break;
                case "expired": status = Status.Expired; break;
                case "single use": status = Status.SingleUse; break;
                case "multiple use": status = Status.MultipleUse; break;
                case "used": status = Status.Used; break;
                default: status = Status.Active; break;
            }

            return status;
        }

        public static string StatusToString(LoyaltyStatus.Status cardStatus)
        {
            string statusString = "active";

            switch (cardStatus)
            {
                case Status.Active: statusString = "active"; break;
                case Status.Inactive: statusString = "inactive"; break;
                case Status.Pending: statusString = "pending"; break;
                case Status.Suspended: statusString = "suspended"; break;
                case Status.Expired: statusString = "expired"; break;
                case Status.SingleUse: statusString = "single use"; break;
                case Status.MultipleUse: statusString = "multiple use"; break;
                case Status.Used: statusString = "used"; break;
                default: statusString = "active"; break;
            }

            return statusString;
        }

        public static string StatusToFriendlyString(LoyaltyStatus.Status cardStatus)
        {
            string statusString = "Active";

            switch (cardStatus)
            {
                case Status.Active: statusString = "Active"; break;
                case Status.Inactive: statusString = "Inactive"; break;
                case Status.Pending: statusString = "Pending"; break;
                case Status.Suspended: statusString = "Suspended"; break;
                case Status.Expired: statusString = "Expired"; break;
                case Status.SingleUse: statusString = "Single Use"; break;
                case Status.MultipleUse: statusString = "Multiple Use"; break;
                case Status.Used: statusString = "Used"; break;
                default: statusString = "Active"; break;
            }

            return statusString;
        }
    }
}
