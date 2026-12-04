using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class EmailDeliveryStatus
    {
        public enum Status
        {
            NA = -1,
            Delivery = 0,
            Bounce = 1,
            Complaint = 2,
            Reject = 3,
            Send = 4,
            Open = 5
        }

        public static Status StringToStatus(string statusString)
        {
            Status deliveryStatus = Status.NA;

            string lowerCase = FormatValue.Replace(statusString.ToLower().Trim(), ' ', '_');

switch (lowerCase)
            {
                case "delivery": deliveryStatus = Status.Delivery; break;
                case "bounce": deliveryStatus = Status.Bounce; break;
                case "complaint": deliveryStatus = Status.Complaint; break;
                case "reject": deliveryStatus = Status.Reject; break;
                case "send": deliveryStatus = Status.Send; break;
                case "open": deliveryStatus = Status.Open; break;
                default: deliveryStatus = Status.NA; break;
            }

            return deliveryStatus;
        }

        public static string StatusToString(Status transactionStatus)
        {
            string statusString = "na";

            switch (transactionStatus)
            {
                case Status.Delivery: statusString = "delivery"; break;
                case Status.Bounce: statusString = "bounce"; break;
                case Status.Complaint: statusString = "complaint"; break;
                case Status.Reject: statusString = "reject"; break;
                case Status.Send: statusString = "send"; break;
                case Status.Open: statusString = "open"; break;
                default: statusString = "na"; break;
            }

            return statusString;
        }
    }
}
