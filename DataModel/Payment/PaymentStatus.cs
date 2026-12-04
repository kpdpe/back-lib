using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class PaymentStatus
    {
        public enum Status
        {
            NA=-1,
            Sucess=0,
            Failed=1,
            Paid=2,
            Pending=3,
            Collected=4
        }

        public static Status StringToStatus(string status)
        {
            Status paymentStatus = Status.NA;

            string lowerCase = FormatValue.Replace(status.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "paid": paymentStatus = Status.Paid; break;
                case "success": paymentStatus = Status.Sucess; break;
                case "failed": paymentStatus = Status.Failed; break;
                case "pending": paymentStatus = Status.Pending; break;
                case "collected": paymentStatus = Status.Collected; break;
                default: paymentStatus = Status.NA; break;
            }

            return paymentStatus;
        }

        public static string StatusToString(Status status)
        {
            string statusString = "na";

            switch (status)
            {
                case Status.Paid: statusString = "paid"; break;
                case Status.Sucess: statusString = "success"; break;
                case Status.Failed: statusString = "failed"; break;
                case Status.Pending: statusString = "pending"; break;
                case Status.Collected: statusString = "collected"; break;
                default: statusString = "na"; break;
            }

            return statusString;
        }

        public static string StatusToFriendlyString(Status status)
        {
            string statusString = "NA";

            switch (status)
            {
                case Status.Paid: statusString = "Paid"; break;
                case Status.Sucess: statusString = "Success"; break;
                case Status.Failed: statusString = "Failed"; break;
                case Status.Pending: statusString = "Pending"; break;
                case Status.Collected: statusString = "Collected"; break;
                default: statusString = "NA"; break;
            }

            return statusString;
        }
    }
}
