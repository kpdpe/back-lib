using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    using ServiceStack.DataAnnotations;
    using System;

    [Alias("ReferralPayoutAttempt")]
    public class ReferralPayoutAttemptDb
    {
        [PrimaryKey]
        public string PayoutAttemptID { get; set; } = "";

        [Index]
        public string RedemptionID { get; set; } = "";

        [Index]
        public string ReferrerAccountID { get; set; } = "";

        public int AttemptNumber { get; set; } = 1;

        public decimal Amount { get; set; } = 0m;
        public string Currency { get; set; } = "USD";

        public string ProcessorTransferID { get; set; } = "";
        public bool Paid { get; set; } = false;

        public string FailureMessage { get; set; } = "";
        public string RequestJson { get; set; } = "";
        public string ResponseJson { get; set; } = "";

        public string IdempotencyKey { get; set; } = "";

        public string Runway { get; set; } = "";

        public DateTime AttemptDate { get; set; } = DateTime.UtcNow;
        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
    }
}
