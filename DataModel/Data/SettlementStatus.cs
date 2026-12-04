using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class SettlementStatus
    {
        public enum Status
        {
            NA = -1,
            Pending=0,
            Settled=1
        }

        public static Status StringToStatus(string statusString)
        {
            Status status = Status.Pending;

            string lowerCase = FormatValue.Replace(statusString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "pending": status = Status.Pending; break;
                case "settled": status = Status.Settled; break;
                default: status = Status.Pending; break;
            }

            return status;
        }

        public static string StatusToString(SettlementStatus.Status status)
        {
            string statusString = "pending";

            switch (status)
            {
                case Status.Pending: statusString = "pending"; break;
                case Status.Settled: statusString = "settled"; break;
                default: statusString = "pending"; break;
            }

            return statusString;
        }

        public static string StatusToFriendlyString(SettlementStatus.Status status)
        {
            string statusString = "Pending";

            switch (status)
            {
                case Status.Pending: statusString = "Pending"; break;
                case Status.Settled: statusString = "Settled"; break;
                default: statusString = "Pending"; break;
            }

            return statusString;
        }
    }
}
