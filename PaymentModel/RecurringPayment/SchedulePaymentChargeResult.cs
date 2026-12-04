using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Payment.Model
{
    public class SchedulePaymentChargeResult
    {
        public bool Success { get; set; }
        public bool IsPending { get; set; }
        public bool RequiresAction { get; set; }
        public bool IsRetryableFailure { get; set; }
        public bool IsFinalFailure { get; set; }

        public string ExternalTransactionID { get; set; } = "";
        public string ExternalStatus { get; set; } = "";
        public string FailureCode { get; set; } = "";
        public string FailureMessage { get; set; } = "";
        public string RequireAction { get; set; } = "";
        public string RequireActionReason { get; set; } = "";

        // keep original if useful for downstream logging/debugging
        public TransactionResult RawTransactionResult { get; set; }
    }
}
