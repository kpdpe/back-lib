using ScanPay.Utility.Model;

namespace ScanPay.DataModel.Model
{
    public class OrganizationStatus
    {
        public enum Status
        {
            NA=-1,
            Open=0,
            Closed=1,
            Suspended=2
        }

        public static Status StringToStatus(string statusString)
        {
            Status status = Status.Open;

            // convert to lowercase and replace empty space to underscore to handle friendly name 
            string lowerCase = FormatValue.Replace(statusString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "na": status = Status.NA; break;
                case "open": status = Status.Open; break;
                case "suspended": status = Status.Suspended; break;
                case "closed": status = Status.Closed; break;
                default: status = Status.NA; break;
            }

            return status;
        }

        public static string StatusToString(OrganizationStatus.Status orgStatus)
        {
            string statusString = "na";

            switch (orgStatus)
            {
                case Status.Open: statusString = "open"; break;
                case Status.Suspended: statusString = "suspended"; break;
                case Status.Closed: statusString = "closed"; break;
                default: statusString = "na"; break;
            }

            return statusString;
        }

        public static string StatusToFriendlyString(OrganizationStatus.Status orgStatus)
        {
            string statusString = "na";

            switch (orgStatus)
            {
                case Status.Open: statusString = "Open"; break;
                case Status.Suspended: statusString = "Suspended"; break;
                case Status.Closed: statusString = "Closed"; break;
                default: statusString = "na"; break;
            }

            return statusString;
        }
    }
}
