using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("CriticalError")]
    public class CriticalErrorDb
    {
        [PrimaryKey]
        public string CriticalErrorID { get; set; } = "";  // ERR#{ErrorHash}

        public string ErrorHash { get; set; } = "";

        public DateTime FirstSeenUtc { get; set; }
        public DateTime LastSeenUtc { get; set; }
        public long Count { get; set; }

        public string EventType { get; set; } = "";
        public string Environment { get; set; } = "";
        public string ServiceName { get; set; } = "";
        public string LambdaName { get; set; } = "";
        public string AwsRequestID { get; set; } = "";

        public string Operation { get; set; } = "";
        public string ExceptionType { get; set; } = "";
        public string ExceptionMessage { get; set; } = "";
        public string StackTrace { get; set; } = "";

        public string CorrelationID { get; set; } = "";
        public string AccountID { get; set; } = "";

        public Dictionary<string, string> Data { get; set; } = new();

        public long ExpiresAt { get; set; }

        // useful index fields later
        public string ServiceKey { get; set; } = "";        // SVC#{Environment}#{ServiceName}
        public string LastSeenUtcSort { get; set; } = "";   // ISO timestamp    }
    }
}
