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
    public static class SchedulePaymentTransactionFactory
    {
        public static SchedulePaymentTransactionDb CreateScheduledTransaction(
            string schedulePaymentTransactionId,
            string schedulePaymentId,
            DateTime dueDateUtc,
            string payerAccountId,
            string payeeAccountId,
            decimal amount,
            decimal tipAmount,
            decimal payerCoverAmount,
            string paymentSourceType,
            string paymentSourceId,
            string paymentSourceName,
            string targetSourceId,
            string targetSourceName,
            string targetSourceType,
            string scheduleType,
            string runway)
        {
            if (string.IsNullOrWhiteSpace(schedulePaymentTransactionId))
                ResponseStatusFactory.BadRequest("schedulePaymentTransactionId is required.");

            if (string.IsNullOrWhiteSpace(schedulePaymentId))
                ResponseStatusFactory.BadRequest("schedulePaymentId is required.");

            var dueDate = SchedulePaymentHelper.BuildDueDate(dueDateUtc);

            var txn = new SchedulePaymentTransactionDb
            {
                SchedulePaymentTransactionID = schedulePaymentTransactionId.Trim(),
                SchedulePaymentID = schedulePaymentId.Trim(),
                DueDate = dueDate,
                ScheduleDueDate = dueDateUtc.ToUniversalTime(),

                PayerAccountID = payerAccountId?.Trim() ?? "",
                PayeeAccountID = payeeAccountId?.Trim() ?? "",

                Amount = amount,
                TipAmount = tipAmount,
                PayerCoverAmount = payerCoverAmount,

                PaymentSourceType = paymentSourceType?.Trim() ?? "",
                PaymentSourceID = paymentSourceId?.Trim() ?? "",
                PaymentSourceName = paymentSourceName?.Trim() ?? "",

                TargetSourceID = targetSourceId?.Trim() ?? "",
                TargetSourceName = targetSourceName?.Trim() ?? "",
                TargetSourceType = targetSourceType?.Trim() ?? "",

                ScheduleType = scheduleType?.Trim() ?? "donation",
                Runway = runway?.Trim() ?? "",

                StatusState = TransactionStatus.StatusToString(TransactionStatus.Status.Scheduled),
                StatusReason = "Scheduled for future processing.",
                CreateDate = DateTime.UtcNow,
                LastUpdate = DateTime.UtcNow,
                AttemptCount = 0
            };

            txn.LogicalChargeKey = SchedulePaymentHelper.BuildLogicalChargeKey(
                txn.SchedulePaymentID,
                txn.DueDate);

            return txn;
        }
    }
}
