using ScanPay.DataModel.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Payment.Model
{
    public static class SchedulePaymentChargeResultMapper
    {
        public static SchedulePaymentChargeResult Map(TransactionResult txResult)
        {
            if (txResult == null)
            {
                return new SchedulePaymentChargeResult
                {
                    Success = false,
                    IsPending = false,
                    RequiresAction = false,
                    IsRetryableFailure = false,
                    IsFinalFailure = true,
                    FailureCode = "null_transaction_result",
                    FailureMessage = "TransactionResult was null.",
                    ExternalStatus = ""
                };
            }

            string status = txResult.Details?.Status ?? txResult.Status ?? "";
            string statusMessage = txResult.Details?.StatusMessage ?? txResult.StatusMessage ?? "";
            string reason = txResult.Details?.Reason ?? statusMessage ?? "";
            string transactionId = txResult.Details?.TransactionID ?? "";
            string externalStatus = status;

            TransactionStatus.Status parsedStatus = TransactionStatus.StringToStatus(status);

            var result = new SchedulePaymentChargeResult
            {
                RawTransactionResult = txResult,
                ExternalTransactionID = transactionId,
                ExternalStatus = externalStatus,
                FailureMessage = reason
            };

            switch (parsedStatus)
            {
                case TransactionStatus.Status.Success:
                case TransactionStatus.Status.Succeeded:
                case TransactionStatus.Status.Completed:
                    result.Success = true;
                    break;

                case TransactionStatus.Status.Processing:
                case TransactionStatus.Status.Pending:
                case TransactionStatus.Status.Settling:
                    result.IsPending = true;
                    break;

                case TransactionStatus.Status.RequireAction:
                    result.RequiresAction = true;
                    result.RequireAction = "payer_action_required";
                    result.RequireActionReason = reason;
                    break;

                case TransactionStatus.Status.Fail:
                case TransactionStatus.Status.Failed:
                case TransactionStatus.Status.Declined:
                    result.IsFinalFailure = true;
                    result.FailureCode = "processor_failed";
                    break;

                default:
                    // safest default if status mapping is unclear
                    result.IsFinalFailure = true;
                    result.FailureCode = "unknown_transaction_status";
                    break;
            }

            return result;
        }
    }
}