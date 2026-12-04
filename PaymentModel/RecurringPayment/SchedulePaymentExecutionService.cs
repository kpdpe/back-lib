using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Payment.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Payment.Model
{
    public class SchedulePaymentExecutionService
    {
        private static readonly TimeSpan LeaseDuration = TimeSpan.FromMinutes(5);

        private readonly ISchedulePaymentGateway _schedulePaymentGateway;

        public SchedulePaymentExecutionService(ISchedulePaymentGateway schedulePaymentGateway)
        {
            _schedulePaymentGateway = schedulePaymentGateway ?? throw ResponseStatusFactory.BadRequest(nameof(schedulePaymentGateway));
        }

        public async Task<SchedulePaymentTransactionDb> ExecuteAsync(
            string schedulePaymentTransactionId,
            ILambdaContext context)
        {
            if (string.IsNullOrWhiteSpace(schedulePaymentTransactionId))
                throw ResponseStatusFactory.BadRequest("schedulePaymentTransactionId is required.");

            var txn = await GetRequiredTransactionAsync(schedulePaymentTransactionId.Trim(), context);

            if (IsFinalSuccess(txn))
                return txn;

            txn = await ClaimLeaseAsync(txn, context);

            try
            {
                bool reuseExistingAttempt = SchedulePaymentAttemptHelper.ShouldReuseExistingAttempt(txn);

                if (reuseExistingAttempt)
                    SchedulePaymentAttemptHelper.ReuseExistingAttempt(txn);
                else
                    SchedulePaymentAttemptHelper.StartNewAttempt(txn);

                // Persist BEFORE outbound processor call
                await SaveAsync(txn, context);

                var request = BuildSchedulePaymentChargeRequest(txn);

                SchedulePaymentChargeResult result = await _schedulePaymentGateway.ChargeAsync(request, context);

                await SaveAsync(txn, context);

                return txn;
            }
            catch (Exception ex)
            {
                await MarkAmbiguousAsync(txn, ex, context);
                throw;
            }
            finally
            {
                await ReleaseLeaseBestEffortAsync(schedulePaymentTransactionId.Trim(), context);
            }
        }

        private static bool IsFinalSuccess(SchedulePaymentTransactionDb txn)
        {
            if (txn == null)
                return false;

            return txn.StatusState == TransactionStatus.StatusToString(TransactionStatus.Status.Completed)
                || !string.IsNullOrWhiteSpace(txn.TransactionID);
        }

        private static SchedulePaymentChargeRequest BuildSchedulePaymentChargeRequest(SchedulePaymentTransactionDb txn)
        {
            return new SchedulePaymentChargeRequest
            {
                SchedulePaymentTransactionID = txn.SchedulePaymentTransactionID,
                LogicalChargeKey = txn.LogicalChargeKey,
                IdempotencyKey = txn.IdempotencyKey,

                PayeeAccountID = txn.PayeeAccountID,
                PayerAccountID = txn.PayerAccountID,

                PaymentSourceType = txn.PaymentSourceType,
                PaymentSourceID = txn.PaymentSourceID,
                PaymentSourceName = txn.PaymentSourceName,

                Amount = txn.Amount,
                TipAmount = txn.TipAmount,
                PayerCoverAmount = txn.PayerCoverAmount,

                TargetSourceID = txn.TargetSourceID,
                TargetSourceType = txn.TargetSourceType,
                ScheduleType = txn.ScheduleType,
                xReference = txn.xReference,
                Runway = txn.Runway
            };
        }

        private async Task<SchedulePaymentTransactionDb> ClaimLeaseAsync(
            SchedulePaymentTransactionDb txn,
            ILambdaContext context)
        {
            DateTime utcNow = DateTime.UtcNow;
            bool leaseExpired = !txn.ProcessingExpireDate.HasValue || txn.ProcessingExpireDate.Value <= utcNow;

            if (!string.IsNullOrWhiteSpace(txn.ProcessingLeaseID) && !leaseExpired)
                throw ResponseStatusFactory.Conflict("Transaction is already being processed.");

            txn.ProcessingLeaseID = Guid.NewGuid().ToString("N");
            txn.ProcessingStartedDate = utcNow;
            txn.ProcessingExpireDate = utcNow.Add(LeaseDuration);
            txn.StatusState = TransactionStatus.StatusToString(TransactionStatus.Status.Processing);
            txn.StatusReason = "Lease claimed for payment execution.";
            txn.LastUpdate = utcNow;

            await SaveAsync(txn, context);
            return txn;
        }

        private async Task MarkAmbiguousAsync(
            SchedulePaymentTransactionDb txn,
            Exception ex,
            ILambdaContext context)
        {
            if (txn == null)
                return;

            txn.StatusState = TransactionStatus.StatusToString(TransactionStatus.Status.Pending);
            txn.StatusReason = "Processor outcome is ambiguous. Safe retry must reuse same idempotency key.";
            txn.FailureCode = "ambiguous_processor_result";
            txn.FailureMessage = ex.Message;
            txn.LastUpdate = DateTime.UtcNow;

            await SaveAsync(txn, context);
        }

        private async Task ReleaseLeaseBestEffortAsync(
            string schedulePaymentTransactionId,
            ILambdaContext context)
        {
            try
            {
                var txn = await GetTransactionAsync(schedulePaymentTransactionId, context);
                if (txn == null)
                    return;

                txn.ProcessingLeaseID = "";
                txn.ProcessingStartedDate = null;
                txn.ProcessingExpireDate = null;
                txn.LastUpdate = DateTime.UtcNow;

                await SaveAsync(txn, context);
            }
            catch
            {
                // best effort
            }
        }

        // Replace these with your real DB calls
        private Task<SchedulePaymentTransactionDb> GetRequiredTransactionAsync(string id, ILambdaContext context)
        {
            throw new NotImplementedException("Wire this to DbCRUD<SchedulePaymentTransactionDb>.GetAsync(...)");
        }

        private Task<SchedulePaymentTransactionDb> GetTransactionAsync(string id, ILambdaContext context)
        {
            throw new NotImplementedException("Wire this to DbCRUD<SchedulePaymentTransactionDb>.GetAsync(...)");
        }

        private Task SaveAsync(SchedulePaymentTransactionDb txn, ILambdaContext context)
        {
            throw new NotImplementedException("Wire this to DbCRUD<SchedulePaymentTransactionDb>.UpdateAsync(...)");
        }
    }
}
