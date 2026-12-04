using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class CardStatus
    {
        public enum Status
        {
            NA = -1,
            Active=0,
            Inactive=1,
            NoBalance=2,
            Pending=3,
            Expired=4
        }

        public static Status StringToStatus(string statusString)
        {
            Status status = Status.Active;

            string lowerCase = FormatValue.Replace(statusString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "active": status = Status.Active; break;
                case "inactive": status = Status.Inactive; break;
                case "no_balance": status = Status.NoBalance; break;
                case "pending": status = Status.Pending; break;
                default: status = Status.Active; break;
            }

            return status;
        }

        public static string StatusToString(CardStatus.Status cardStatus)
        {
            string statusString = "active";

            switch (cardStatus)
            {
                case Status.Active: statusString = "active"; break;
                case Status.Inactive: statusString = "inactive"; break;
                case Status.NoBalance: statusString = "no_balance"; break;
                case Status.Pending: statusString = "pending"; break;
                default: statusString = "active"; break;
            }

            return statusString;
        }

        public static string StatusToFriendlyString(CardStatus.Status cardStatus)
        {
            string statusString = "Active";

            switch (cardStatus)
            {
                case Status.Active: statusString = "Active"; break;
                case Status.Inactive: statusString = "Inactive"; break;
                case Status.NoBalance: statusString = "No Balance"; break;
                case Status.Pending: statusString = "Pending"; break;
                default: statusString = "Active"; break;
            }

            return statusString;
        }
    }
}
