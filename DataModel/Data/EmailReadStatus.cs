using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class EmailReadStatus
    {
        public enum Status
        {
            NA = -1,
            Read = 0,
            Unread = 1
        }

        public static Status StringToStatus(string statusString)
        {
            Status deliveryStatus = Status.NA;

            string lowerCase = FormatValue.Replace(statusString.ToLower().Trim(), ' ', '_');

switch (lowerCase)
            {
                case "read": deliveryStatus = Status.Read; break;
                case "unread": deliveryStatus = Status.Unread; break;
                default: deliveryStatus = Status.NA; break;
            }

            return deliveryStatus;
        }

        public static string StatusToString(Status transactionStatus)
        {
            string statusString = "na";

            switch (transactionStatus)
            {
                case Status.Read: statusString = "read"; break;
                case Status.Unread: statusString = "unread"; break;

                default: statusString = "na"; break;
            }

            return statusString;
        }
    }
}
