using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public static class AIRecommendationStatus
    {
        public const string Processing = "processing";
        public const string Queued = "queued";
        public const string Generated = "generated";
        public const string Failed = "failed";
        public const string Accepted = "accepted";
        public const string Rejected = "rejected";
    }
}
