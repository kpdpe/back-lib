using Geocoding.MapQuest;
using ScanPay.DataModel.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Payment.Model
{
    public static class SchedulePaymentAttemptHelper
    {
        public static void StartNewAttempt(SchedulePaymentTransactionDb txn)
        {
            if (txn == null)
                throw ResponseStatusFactory.BadRequest(nameof(txn));

            txn.AttemptCount = Math.Max(0, txn.AttemptCount) + 1;
            txn.LastAttemptDate = DateTime.UtcNow;
            txn.IdempotencyKey = SchedulePaymentHelper.BuildIdempotencyKey(
                txn.SchedulePaymentTransactionID,
                txn.AttemptCount);

            txn.StatusState = TransactionStatus.StatusToString(TransactionStatus.Status.Processing);
            txn.StatusReason = "Starting new attempt.";
            txn.LastUpdate = DateTime.UtcNow;
        }

        public static void ReuseExistingAttempt(SchedulePaymentTransactionDb txn)
        {
            if (txn == null)
                throw ResponseStatusFactory.BadRequest(nameof(txn));

            if (string.IsNullOrWhiteSpace(txn.IdempotencyKey))
                throw ResponseStatusFactory.BadRequest("Cannot reuse attempt without an existing ProcessorIdempotencyKey.");

            if (txn.AttemptCount <= 0)
                throw ResponseStatusFactory.BadRequest("Cannot reuse attempt when AttemptCount is not set.");

            txn.LastAttemptDate = DateTime.UtcNow;
            txn.StatusState = TransactionStatus.StatusToString(TransactionStatus.Status.Processing);
            txn.StatusReason = "Retrying same processor attempt with same idempotency key.";
            txn.LastUpdate = DateTime.UtcNow;
        }

        public static bool ShouldReuseExistingAttempt(SchedulePaymentTransactionDb txn)
        {
            if (txn == null)
                return false;

            if (string.IsNullOrWhiteSpace(txn.IdempotencyKey))
                return false;

            if (txn.AttemptCount <= 0)
                return false;

            return txn.StatusState == TransactionStatus.StatusToString(TransactionStatus.Status.Processing)
                || txn.StatusState == TransactionStatus.StatusToString(TransactionStatus.Status.Pending);
        }
    }
}