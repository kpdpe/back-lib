using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceStack.DataAnnotations;


namespace ScanPay.DataModel.Model
{
    [Alias("CriticalErrorOccurrence")]
    public class CriticalErrorOccurrenceDb
    {
        [PrimaryKey]
        public string CriticalErrorOccurrenceID { get; set; } = "";  // OCC#{Guid}

        public string ErrorHash { get; set; } = "";

        public DateTime TimestampUtc { get; set; }

        public string Environment { get; set; } = "";

        public string ServiceName { get; set; } = "";

        public string LambdaName { get; set; } = "";
            
        public string Operation { get; set; } = "";

        public string ExceptionType { get; set; } = "";
            
        public string ExceptionMessage { get; set; } = "";
            
        public string CorrelationID { get; set; } = "";
            
        public string AccountID { get; set; } = "";

        public Dictionary<string, string> Data { get; set; } = new();
            
        public long ExpiresAt { get; set; }
    }
}

