using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class WebhookEventDeliveryStatus
    {
        public enum Status
        {
            NA=-1,
            Delivered=0,
            NotDeliver=1,
            NotDeliver401=2,
            NotDeliver403=3,
            NotDeliver500=4
        }

        public static Status StringToStatus(string statusString)
        {
            Status status = Status.NA;

            string lowerCase = statusString.ToLower().Trim();
switch (lowerCase)
            {
                case "na": status = Status.NA; break;
                case "delivered": status = Status.Delivered; break;
                case "not_deliver": status = Status.NotDeliver; break;
                case "not_deliver_401": status = Status.NotDeliver401; break;
                case "not_deliver_403": status = Status.NotDeliver403; break;
                case "not_deliver_500": status = Status.NotDeliver500; break;
                default: status = Status.NA; break;
            }

            return status;
        }

        public static string StatusToString(WebhookEventDeliveryStatus.Status status)
        {
            string statusString = "na";

            switch (status)
            {
                case Status.NA: statusString="na";  break;
                case Status.Delivered: statusString = "delivered"; break;
                case Status.NotDeliver: statusString = "not_deliver"; break;
                case Status.NotDeliver401: statusString = "not_deliver_401"; break;
                case Status.NotDeliver403: statusString = "not_deliver_403"; break;
                case Status.NotDeliver500: statusString = "not_deliver_500"; break;
                default: statusString = "na"; break;
            }

            return statusString;
        }
    }
}
