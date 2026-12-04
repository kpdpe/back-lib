using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public static class TaskStatus
    {
        public const string Scheduled =
            "scheduled";

        public const string Processing =
            "processing";

        public const string Completed =
            "completed";

        public const string Failed =
            "failed";

        public const string Retry =
            "retry";

        public const string Cancelled =
            "cancelled";
    }
}
