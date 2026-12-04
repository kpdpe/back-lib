using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class MaritalStatus
    {
        public enum Status
        {
            Single = 1,
            Married = 2,
            Divorced = 3,
            Widowed = 4,
            Other = 5,
        }

        public static Status StringToStatus(string type)
        {
            Status statusType = Status.Other;

            string lowerCase = FormatValue.Replace(type.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "single": statusType = Status.Single; break;
                case "married": statusType = Status.Married; break;
                case "divorced": statusType = Status.Divorced; break;
                case "widowed": statusType = Status.Widowed; break;
                case "other": statusType = Status.Other; break;
                default: statusType = Status.Other; break;
            }

            return statusType;
        }

        public static string StatusToString(Status statusType)
        {
            string typeString = "other";

            switch (statusType)
            {
                case Status.Other: typeString = "other"; break;
                case Status.Single: typeString = "single"; break;
                case Status.Divorced: typeString = "divorced"; break;
                case Status.Widowed: typeString = "widowed"; break;
                default: typeString = "other"; break;
            }

            return typeString;
        }
    }
}
