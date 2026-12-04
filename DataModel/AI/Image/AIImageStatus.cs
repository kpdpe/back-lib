using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public static class AIImageStatus
    {
        public const string NotRequested =
            "not_requested";

        public const string Pending =
            "pending";

        public const string Processing =
            "processing";

        public const string Generated =
            "generated";

        public const string Failed =
            "failed";
    }
}
