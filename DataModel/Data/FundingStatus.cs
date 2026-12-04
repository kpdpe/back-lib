using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class FundingStatus
    {
        public enum Status
        {
            NA=-1,
            Success=0,
            Failed=1,
            Pending=2,
            Completed=3,
            Created=4,
            Activated=5,
            Settled=6,
            Incomplete=7,
            Rejected=8,
            AlreadyCompleted=9,
            Approved=10,
            Unapproved=11
        }

        public static Status StringToStatus(string statusString)
        {
            Status status = Status.NA;

            string lowerCase = FormatValue.Replace(statusString.ToLower(), ' ', '_');
            switch (lowerCase)
            {
                case "na": status = Status.NA; break;
                case "completed": status = Status.Completed; break;
                case "pending": status = Status.Pending; break;
                case "success": status = Status.Success; break;
                case "failed": status = Status.Failed; break;
                case "created": status = Status.Created; break;
                case "activated": status = Status.Activated; break;
                case "settled": status = Status.Settled; break;
                case "incomplete": status = Status.Incomplete; break;
                case "rejected": status = Status.Rejected; break;
                case "already_completed": status = Status.AlreadyCompleted; break;
                case "approved": status = Status.Approved; break;
                case "unapproved": status = Status.Unapproved; break;
                default: status = Status.NA; break;
            }

            return status;
        }

        public static string StatusToString(FundingStatus.Status fundingStatus)
        {
            string statusString = "na";

            switch (fundingStatus)
            {
                case Status.NA: statusString = "na"; break;
                case Status.Completed: statusString = "completed"; break;
                case Status.Pending: statusString = "pending"; break;
                case Status.Success: statusString = "success"; break;
                case Status.Failed: statusString = "failed"; break;
                case Status.Created: statusString = "created"; break;
                case Status.Activated: statusString = "activated"; break;
                case Status.Settled: statusString = "settled"; break;
                case Status.Incomplete: statusString = "incomplete"; break;
                case Status.Rejected: statusString = "rejected"; break;
                case Status.AlreadyCompleted: statusString = "already_completed"; break;
                case Status.Approved: statusString = "approved"; break;
                case Status.Unapproved: statusString = "unapproved"; break;
                default: statusString = "success"; break;
            }

            return statusString;
        }

        public static string StatusToFriendlyString(FundingStatus.Status fundingStatus)
        {
            string statusString = "success";

            switch (fundingStatus)
            {
                case Status.NA: statusString = "NA"; break;
                case Status.Completed: statusString = "Completed"; break;
                case Status.Pending: statusString = "Pending"; break;
                case Status.Success: statusString = "Success"; break;
                case Status.Failed: statusString = "Failed"; break;
                case Status.Created: statusString = "Created"; break;
                case Status.Activated: statusString = "Activated"; break;
                case Status.Settled: statusString = "Settled"; break;
                case Status.Incomplete: statusString = "Incomplete"; break;
                case Status.Rejected: statusString = "Rejected"; break;
                case Status.AlreadyCompleted: statusString = "Already Completed"; break;
                case Status.Approved: statusString = "Approved"; break;
                case Status.Unapproved: statusString = "Unapproved"; break;
                default: statusString = "Success"; break;
            }

            return statusString;
        }
    }
}
