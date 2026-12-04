using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Processor.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using ServiceStack.Aws.DynamoDb;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Referral.Model
{
    public static class ReferralRedemptionService
    {
        private const string OperationName = "ReferralRedemptionService";
        private static readonly AmazonDynamoDBClient DbClient = new AmazonDynamoDBClient();

        private static PocoDynamo CreateDb()
        {
            return new PocoDynamo(DbClient);
        }

        private static string NormalizeCurrency(string currency)
        {
            return string.IsNullOrWhiteSpace(currency)
                ? "USD"
                : currency.Trim().ToUpperInvariant();
        }

        public static async Task<ReferralRedemptionDb> RequestManualCollectionAsync(
            string referrerAccountID,
            decimal requestedAmount,
            decimal minimumThreshold,
            ILambdaContext context)
        {
            const string operation = "RequestManualCollectionAsync";

            if (FormatValue.EmptyValue(referrerAccountID))
                throw ResponseStatusFactory.BadRequest("ReferrerAccountID is required.");

            if (requestedAmount <= 0)
                throw ResponseStatusFactory.BadRequest("Requested amount must be greater than zero.");

            string runway = AWSBaseClass.GetAlias(context);
            DateTime now = DateTime.UtcNow;

            decimal amount = Math.Round(requestedAmount, 2);

            decimal availableAmount =
                await ReferralCommissionService.GetAvailableCommissionForPayoutAsync(
                    referrerAccountID,
                    context);

            if (availableAmount < minimumThreshold)
            {
                throw ResponseStatusFactory.BadRequest(
                    $"Available commission must be at least {minimumThreshold:C} before collection.");
            }

            if (amount > availableAmount)
            {
                throw ResponseStatusFactory.BadRequest(
                    $"Requested amount exceeds available commission balance of {availableAmount:C}.");
            }

            var redemption = new ReferralRedemptionDb
            {
                RedemptionID = FormatValue.NewID(),
                ReferrerAccountID = referrerAccountID,
                Amount = amount,
                Currency = "USD",
                Status = ReferralRedemptionStatus.Requested,
                RedemptionType = ReferralRedemptionType.Manual,
                RequestedDate = now,
                CreateDate = now,
                LastUpdate = now,
                Runway = runway
            };

            bool redemptionCreated = false;
            bool commissionsReserved = false;

            try
            {
                await DbCRUD<ReferralRedemptionDb>.CreateAsync(
                    redemption,
                    context);

                redemptionCreated = true;

                ReferralCommissionReservationResult reservation =
                    await ReferralCommissionService
                        .MarkAvailableCommissionsAsPayableAsync(
                            referrerAccountID,
                            redemption.RedemptionID,
                            amount,
                            context);

                commissionsReserved =
                    reservation != null &&
                    reservation.Count > 0;

                await ReferralBalanceService.MoveAvailableToRedeemedAsync(
                    referrerAccountID: referrerAccountID,
                    amount: reservation.Amount,
                    count: reservation.Count,
                    runway: runway,
                    context: context,
                    currency: redemption.Currency);

                context?.Logger?.LogLine(
                    $"{OperationName}::{operation}: " +
                    $"Collection request created. " +
                    $"RedemptionID={redemption.RedemptionID}, " +
                    $"RequestedAmount={amount}, " +
                    $"ReservedAmount={reservation.Amount}, " +
                    $"ReservedCount={reservation.Count}");
                return redemption;
            }
            catch (ResponseStatusException)
            {
                await RollbackManualCollectionAsync(
                    redemption,
                    redemptionCreated,
                    commissionsReserved,
                    context);

                throw;
            }
            catch (Exception ex)
            {
                await RollbackManualCollectionAsync(
                    redemption,
                    redemptionCreated,
                    commissionsReserved,
                    context);

                context?.Logger?.LogLine(
                    $"{OperationName}::{operation} failed: {ex}");

                throw ResponseStatusFactory.Failed(
                    $"{OperationName}::{operation} encountered an error.");
            }
        }

        public static async Task<ReferralRedemptionDb> MarkProcessingAsync(
            string redemptionID,
            ILambdaContext context)
        {
            const string operation = "MarkProcessingAsync";

            try
            {
                if (FormatValue.EmptyValue(redemptionID))
                {
                    throw ResponseStatusFactory.BadRequest(
                        $"{OperationName}::{operation} - redemptionID is required.");
                }

                ReferralRedemptionDb redemption =
                    await DbCRUD<ReferralRedemptionDb>.ReadAsync(
                        redemptionID,
                        context);

                if (redemption == null)
                {
                    context?.Logger?.LogLine(
                        $"{OperationName}::{operation}: " +
                        $"Redemption not found. RedemptionID={redemptionID}");

                    return null;
                }

                if (string.Equals(
                        redemption.Status,
                        ReferralRedemptionStatus.Paid,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return redemption;
                }

                if (string.Equals(
                        redemption.Status,
                        ReferralRedemptionStatus.Processing,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return redemption;
                }

                if (!string.Equals(
                        redemption.Status,
                        ReferralRedemptionStatus.Requested,
                        StringComparison.OrdinalIgnoreCase))
                {
                    throw ResponseStatusFactory.BadRequest(
                        $"Redemption cannot be processed from status " +
                        $"'{redemption.Status}'. " +
                        $"RedemptionID={redemptionID}");
                }

                DateTime utcNow = DateTime.UtcNow;

                await DbCRUD<ReferralRedemptionDb>.UpdateAsync(
                    redemptionID,
                    context,
                    put: () => new ReferralRedemptionDb
                    {
                        Status = ReferralRedemptionStatus.Processing,
                        ProcessingDate = utcNow,
                        LastUpdate = utcNow
                    });

                redemption.Status =
                    ReferralRedemptionStatus.Processing;

                redemption.ProcessingDate =
                    utcNow;

                redemption.LastUpdate =
                    utcNow;

                context?.Logger?.LogLine(
                    $"{OperationName}::{operation}: " +
                    $"Redemption marked processing. " +
                    $"RedemptionID={redemptionID}, " +
                    $"Amount={redemption.Amount}, " +
                    $"ReferrerAccountID={redemption.ReferrerAccountID}");

                return redemption;
            }
            catch (ResponseStatusException)
            {
                throw;
            }
            catch (Exception ex)
            {
                context?.Logger?.LogLine(
                    $"{OperationName}::{operation} failed. " +
                    $"RedemptionID={redemptionID}, " +
                    $"Error={ex}");

                throw ResponseStatusFactory.Failed(
                    $"{OperationName}::{operation} encountered an error.");
            }
        }

        public static async Task<ReferralRedemptionDb> MarkPaidAsync(
            string redemptionID,
            string processorPayoutID,
            ILambdaContext context)
        {
            const string operation = "MarkPaid";

            try
            {
                if (FormatValue.EmptyValue(redemptionID))
                    throw ResponseStatusFactory.BadRequest(
                        $"{OperationName}::{operation} - redemptionID is required.");

                ReferralRedemptionDb redemption =
                    await DbCRUD<ReferralRedemptionDb>.ReadAsync(
                        redemptionID,
                        context);

                if (redemption == null)
                    return null;

                if (redemption.Status.Equals(
                        ReferralRedemptionStatus.Paid,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return redemption;
                }

                DateTime utcNow = DateTime.UtcNow;

                redemption.Status = ReferralRedemptionStatus.Paid;
                redemption.ProcessorPayoutID =
                    processorPayoutID ?? DefaultValue.EMPTY_STRING;
                redemption.PaidDate = utcNow;
                redemption.LastUpdate = utcNow;

                await DbCRUD<ReferralRedemptionDb>.UpdateAsync(
                    redemptionID,
                    context,
                    put: () => new ReferralRedemptionDb
                    {
                        Status = redemption.Status,
                        LastUpdate = redemption.LastUpdate,
                        PaidDate = redemption.PaidDate,
                        ProcessorPayoutID = redemption.ProcessorPayoutID
                    });

                List<ReferralCommissionDb> rows =
                    await ReferralCommissionService.GetByRedemptionIDAsync(
                        redemptionID,
                        context);

                foreach (ReferralCommissionDb row in rows)
                {
                    if (row == null ||
                        FormatValue.EmptyValue(row.CommissionID))
                    {
                        continue;
                    }

                    if (row.Status.Equals(
                            ReferralCommissionStatus.Paid,
                            StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    await DbCRUD<ReferralCommissionDb>.UpdateAsync(
                        row.CommissionID,
                        context,
                        put: () => new ReferralCommissionDb
                        {
                            Status =
                                ReferralCommissionStatus.Paid,

                            PaidDate =
                                row.PaidDate ?? utcNow,

                            RedemptionID =
                                redemptionID,

                            LastUpdate =
                                utcNow
                        });

                    row.Status =
                        ReferralCommissionStatus.Paid;

                    row.PaidDate ??=
                        utcNow;

                    row.RedemptionID =
                        redemptionID;

                    row.LastUpdate =
                        utcNow;
                }
                return redemption;
            }
            catch (ResponseStatusException)
            {
                throw;
            }
            catch (Exception ex)
            {
                context?.Logger?.LogLine(
                    $"{OperationName}::{operation} failed: {ex}");

                throw ResponseStatusFactory.Failed(
                    $"{OperationName}::{operation} encountered an error.");
            }
        }

        public static async Task<ReferralRedemptionDb> MarkFailedAsync(
            string redemptionID,
            string failureReason,
            ILambdaContext context)
        {
            const string operation = "MarkFailedAsync";

            try
            {
                if (FormatValue.EmptyValue(redemptionID))
                {
                    throw ResponseStatusFactory.BadRequest(
                        $"{OperationName}::{operation} - redemptionID is required.");
                }

                ReferralRedemptionDb redemption =
                    await DbCRUD<ReferralRedemptionDb>.ReadAsync(
                        redemptionID,
                        context);

                if (redemption == null)
                {
                    context?.Logger?.LogLine(
                        $"{OperationName}::{operation}: " +
                        $"Redemption not found. RedemptionID={redemptionID}");

                    return null;
                }

                if (string.Equals(
                        redemption.Status,
                        ReferralRedemptionStatus.Paid,
                        StringComparison.OrdinalIgnoreCase))
                {
                    throw ResponseStatusFactory.BadRequest(
                        "Cannot fail a paid redemption.");
                }

                /*
                 * Idempotency protection.
                 * Do not restore balances or commissions again.
                 */
                if (string.Equals(
                        redemption.Status,
                        ReferralRedemptionStatus.Failed,
                        StringComparison.OrdinalIgnoreCase))
                {
                    context?.Logger?.LogLine(
                        $"{OperationName}::{operation}: " +
                        $"Redemption already failed. " +
                        $"RedemptionID={redemptionID}");

                    return redemption;
                }

                if (string.Equals(
                        redemption.Status,
                        ReferralRedemptionStatus.Canceled,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return redemption;
                }

                DateTime utcNow = DateTime.UtcNow;

                int releasedCount =
                    await ReleasePayableCommissionsAsync(
                        redemptionID,
                        context);

                /*
                 * IMPORTANT:
                 * This method should move reserved/redeemed balance
                 * back to available. Do not call AdjustAvailableAsync
                 * in addition to this or you may double-credit.
                 */
                await ReferralBalanceService.MoveRedeemedToAvailableAsync(
                    referrerAccountID: redemption.ReferrerAccountID,
                    amount: redemption.Amount,
                    count: releasedCount,
                    runway: redemption.Runway,
                    context: context,
                    currency: redemption.Currency);

                await DbCRUD<ReferralRedemptionDb>.UpdateAsync(
                    redemptionID,
                    context,
                    put: () => new ReferralRedemptionDb
                    {
                        Status = ReferralRedemptionStatus.Failed,
                        FailureReason =
                            failureReason ?? DefaultValue.EMPTY_STRING,
                        FailedDate = utcNow,
                        LastUpdate = utcNow
                    });

                redemption.Status =
                    ReferralRedemptionStatus.Failed;

                redemption.FailureReason =
                    failureReason ?? DefaultValue.EMPTY_STRING;

                redemption.FailedDate =
                    utcNow;

                redemption.LastUpdate =
                    utcNow;

                context?.Logger?.LogLine(
                    $"{OperationName}::{operation}: " +
                    $"Redemption marked failed. " +
                    $"RedemptionID={redemptionID}, " +
                    $"ReleasedCommissionCount={releasedCount}, " +
                    $"Amount={redemption.Amount}, " +
                    $"FailureReason={redemption.FailureReason}");

                return redemption;
            }
            catch (ResponseStatusException)
            {
                throw;
            }
            catch (Exception ex)
            {
                context?.Logger?.LogLine(
                    $"{OperationName}::{operation} failed. " +
                    $"RedemptionID={redemptionID}, " +
                    $"Error={ex}");

                throw ResponseStatusFactory.Failed(
                    $"{OperationName}::{operation} encountered an error.");
            }
        }

        public static async Task<ReferralRedemptionDb> CancelRequestedAsync(
            string redemptionID,
            ILambdaContext context)
        {
            const string operation = "CancelRequestedAsync";

            try
            {
                if (FormatValue.EmptyValue(redemptionID))
                {
                    throw ResponseStatusFactory.BadRequest(
                        $"{OperationName}::{operation} - redemptionID is required.");
                }

                ReferralRedemptionDb redemption =
                    await DbCRUD<ReferralRedemptionDb>.ReadAsync(
                        redemptionID,
                        context);

                if (redemption == null)
                {
                    context?.Logger?.LogLine(
                        $"{OperationName}::{operation}: " +
                        $"Redemption not found. RedemptionID={redemptionID}");

                    return null;
                }

                if (string.Equals(
                        redemption.Status,
                        ReferralRedemptionStatus.Paid,
                        StringComparison.OrdinalIgnoreCase))
                {
                    throw ResponseStatusFactory.BadRequest(
                        "Cannot cancel a paid redemption.");
                }

                if (string.Equals(
                        redemption.Status,
                        ReferralRedemptionStatus.Canceled,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return redemption;
                }

                if (!string.Equals(
                        redemption.Status,
                        ReferralRedemptionStatus.Requested,
                        StringComparison.OrdinalIgnoreCase))
                {
                    throw ResponseStatusFactory.BadRequest(
                        $"Only requested redemptions may be canceled. " +
                        $"CurrentStatus={redemption.Status}, " +
                        $"RedemptionID={redemptionID}");
                }

                DateTime utcNow = DateTime.UtcNow;

                int releasedCount =
                    await ReleasePayableCommissionsAsync(
                        redemptionID,
                        context);

                await ReferralBalanceService.MoveRedeemedToAvailableAsync(
                    referrerAccountID: redemption.ReferrerAccountID,
                    amount: redemption.Amount,
                    count: releasedCount,
                    runway: redemption.Runway,
                    context: context,
                    currency: redemption.Currency);

                await DbCRUD<ReferralRedemptionDb>.UpdateAsync(
                    redemptionID,
                    context,
                    put: () => new ReferralRedemptionDb
                    {
                        Status = ReferralRedemptionStatus.Canceled,
                        CanceledDate = utcNow,
                        LastUpdate = utcNow
                    });

                redemption.Status =
                    ReferralRedemptionStatus.Canceled;

                redemption.CanceledDate =
                    utcNow;

                redemption.LastUpdate =
                    utcNow;

                context?.Logger?.LogLine(
                    $"{OperationName}::{operation}: " +
                    $"Redemption canceled. " +
                    $"RedemptionID={redemptionID}, " +
                    $"ReleasedCommissionCount={releasedCount}, " +
                    $"Amount={redemption.Amount}");

                return redemption;
            }
            catch (ResponseStatusException)
            {
                throw;
            }
            catch (Exception ex)
            {
                context?.Logger?.LogLine(
                    $"{OperationName}::{operation} failed. " +
                    $"RedemptionID={redemptionID}, " +
                    $"Error={ex}");

                throw ResponseStatusFactory.Failed(
                    $"{OperationName}::{operation} encountered an error.");
            }
        }

        public static async Task<ReferralRedemptionDb> ProcessPayoutAsync(
            string redemptionID,
            ILambdaContext context)
        {
            const string operation = "ProcessPayoutAsync";

            if (FormatValue.EmptyValue(redemptionID))
            {
                throw ResponseStatusFactory.BadRequest(
                    "redemptionID is required.");
            }

            /*
             * Read the current state before attempting any transition.
             */
            ReferralRedemptionDb existing =
                await DbCRUD<ReferralRedemptionDb>.ReadAsync(
                    redemptionID,
                    context);

            if (existing == null)
            {
                context?.Logger?.LogLine(
                    $"{OperationName}::{operation}: " +
                    $"Redemption was not found. " +
                    $"RedemptionID={redemptionID}");

                return null;
            }

            /*
             * Idempotent success:
             * if the payout has already completed, return the record
             * without creating another processor transfer.
             */
            if (string.Equals(
                    existing.Status,
                    ReferralRedemptionStatus.Paid,
                    StringComparison.OrdinalIgnoreCase))
            {
                context?.Logger?.LogLine(
                    $"{OperationName}::{operation}: " +
                    $"Redemption is already paid. " +
                    $"RedemptionID={redemptionID}, " +
                    $"ProcessorPayoutID={existing.ProcessorPayoutID}");

                return existing;
            }

            /*
             * Only requested redemptions may begin payout processing.
             *
             * This prevents failed, canceled, legacy pending, and
             * already-processing records from accidentally creating
             * another processor transfer.
             */
            if (!string.Equals(
                    existing.Status,
                    ReferralRedemptionStatus.Requested,
                    StringComparison.OrdinalIgnoreCase))
            {
                throw ResponseStatusFactory.BadRequest(
                    $"Redemption cannot be processed from status " +
                    $"'{existing.Status}'. " +
                    $"RedemptionID={redemptionID}");
            }

            if (existing.Amount <= 0)
            {
                throw ResponseStatusFactory.BadRequest(
                    "Redemption amount must be greater than zero.");
            }

            if (FormatValue.EmptyValue(existing.ReferrerAccountID))
            {
                throw ResponseStatusFactory.BadRequest(
                    "Redemption ReferrerAccountID is required.");
            }

            /*
             * MarkProcessingAsync should enforce:
             *
             * requested -> processing
             *
             * It should reject failed, canceled, pending, and other
             * unsupported states.
             */
            ReferralRedemptionDb redemption =
                await MarkProcessingAsync(
                    redemptionID,
                    context);

            if (redemption == null)
                return null;

            string currency =
                string.IsNullOrWhiteSpace(redemption.Currency)
                    ? "USD"
                    : redemption.Currency.Trim().ToUpperInvariant();

            /*
             * Use exactly the same idempotency key on both the processor
             * request and the persisted payout-attempt record.
             */
            string idempotencyKey =
                $"referral-payout:{redemption.RedemptionID}";

            var payoutRequest = new PayoutAccountRequest
            {
                AccountID = redemption.ReferrerAccountID,
                Amount = redemption.Amount,
                Currency = currency,

                Description =
                    $"Referral redemption payout for RedemptionID: " +
                    $"{redemption.RedemptionID}",

                ReferenceID = redemption.RedemptionID,
                IdempotencyKey = idempotencyKey,

                TransactionType =
                    TransactionType.TypeToString(
                        TransactionType.Type.ReferralCommission),

                TransactionTypeID = redemption.RedemptionID
            };

            DateTime attemptDate = DateTime.UtcNow;
            string attemptID = FormatValue.NewID();

            var attempt = new ReferralPayoutAttemptDb
            {
                PayoutAttemptID = attemptID,
                RedemptionID = redemption.RedemptionID,
                ReferrerAccountID = redemption.ReferrerAccountID,
                AttemptNumber = 1,
                Amount = redemption.Amount,
                Currency = currency,

                RequestJson =
                    Newtonsoft.Json.JsonConvert.SerializeObject(
                        payoutRequest),

                IdempotencyKey = idempotencyKey,
                Runway = redemption.Runway,
                AttemptDate = attemptDate,
                LastUpdate = attemptDate
            };

            await DbCRUD<ReferralPayoutAttemptDb>.CreateAsync(
                attempt,
                context);

            context?.Logger?.LogLine(
                $"{OperationName}::{operation}: " +
                $"Starting referral payout. " +
                $"RedemptionID={redemption.RedemptionID}, " +
                $"PayoutAttemptID={attemptID}, " +
                $"ReferrerAccountID={redemption.ReferrerAccountID}, " +
                $"Amount={redemption.Amount}, " +
                $"Currency={currency}, " +
                $"Runway={redemption.Runway}, " +
                $"IdempotencyKey={idempotencyKey}");

            try
            {
                PayoutAccountResponse response =
                    await ProcessorOperation.PayAccountAsync(
                        transferRequest: payoutRequest,
                        context: context);

                attempt.ResponseJson =
                    Newtonsoft.Json.JsonConvert.SerializeObject(
                        response);

                attempt.Paid =
                    FormatValue.NotNull(response) &&
                    response.Paid;

                attempt.ProcessorTransferID =
                    response?.TransferID ??
                    DefaultValue.EMPTY_STRING;

                attempt.FailureMessage =
                    response?.FailureMessage ??
                    DefaultValue.EMPTY_STRING;

                attempt.LastUpdate = DateTime.UtcNow;

                await DbCRUD<ReferralPayoutAttemptDb>.UpdateAsync(
                    attemptID,
                    context,
                    put: () => new ReferralPayoutAttemptDb
                    {
                        ResponseJson = attempt.ResponseJson,
                        Paid = attempt.Paid,
                        ProcessorTransferID =
                            attempt.ProcessorTransferID,
                        FailureMessage = attempt.FailureMessage,
                        LastUpdate = attempt.LastUpdate
                    });

                if (attempt.Paid)
                {
                    context?.Logger?.LogLine(
                        $"{OperationName}::{operation}: " +
                        $"Referral payout succeeded. " +
                        $"RedemptionID={redemption.RedemptionID}, " +
                        $"PayoutAttemptID={attemptID}, " +
                        $"ProcessorTransferID=" +
                        $"{attempt.ProcessorTransferID}");

                    return await MarkPaidAsync(
                        redemptionID: redemption.RedemptionID,
                        processorPayoutID:
                            attempt.ProcessorTransferID,
                        context: context);
                }
            }
            catch (Exception ex)
            {
                // A successful transfer must never be released for collection again,
                // even if persisting its result fails. Leave it for reconciliation.
                if (attempt.Paid)
                {
                    context?.Logger?.LogLine(
                        $"{OperationName}::{operation}: Successful payout requires reconciliation. " +
                        $"RedemptionID={redemption.RedemptionID}, " +
                        $"ProcessorTransferID={attempt.ProcessorTransferID}, Error={ex}");
                    throw;
                }

                attempt.Paid = false;
                attempt.FailureMessage =
                    ex.Message ??
                    "Unknown payout processing error.";

                attempt.LastUpdate = DateTime.UtcNow;

                try
                {
                    await DbCRUD<ReferralPayoutAttemptDb>.UpdateAsync(
                        attemptID,
                        context,
                        put: () => new ReferralPayoutAttemptDb
                        {
                            Paid = false,
                            FailureMessage =
                                attempt.FailureMessage,
                            LastUpdate =
                                attempt.LastUpdate
                        });
                }
                catch (Exception attemptUpdateException)
                {
                    context?.Logger?.LogLine(
                        $"{OperationName}::{operation}: " +
                        $"Failed updating payout attempt after error. " +
                        $"PayoutAttemptID={attemptID}, " +
                        $"Error={attemptUpdateException}");
                }

            }

            // Both unsuccessful responses and exceptions (including
            // ResponseStatusException) converge here. Recovery errors propagate
            // without entering the processor catch and repeating balance recovery.
            string failureMessage = FormatValue.NotEmptyValue(attempt.FailureMessage)
                ? attempt.FailureMessage
                : "The payout processor returned an unsuccessful response.";
            string failureReason = $"Payout failed: {failureMessage}";

            await MarkFailedAsync(
                redemptionID: redemption.RedemptionID,
                failureReason: failureReason,
                context: context);

            throw ResponseStatusFactory.Failed(failureReason);
        }

        public static async Task<List<ReferralPayoutHistoryItem>>
            BuildPayoutHistoryAsync(
                string referrerAccountID,
                ILambdaContext context)
        {
            if (FormatValue.EmptyValue(
                    referrerAccountID))
            {
                return new List<
                    ReferralPayoutHistoryItem>();
            }

            List<ReferralRedemptionDb> redemptions =
                await GetRedemptionDbByReferrerAccountIDAsync(
                    referrerAccountID,
                    context);

            var history =
                new List<ReferralPayoutHistoryItem>();

            foreach (
                ReferralRedemptionDb redemption
                in redemptions)
            {
                if (redemption == null)
                {
                    continue;
                }

                if (!string.Equals(
                        redemption.Status,
                        ReferralRedemptionStatus.Paid,
                        StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                List<ReferralCommissionDb> commissions =
                    await ReferralCommissionService
                        .GetByRedemptionIDAsync(
                            redemption.RedemptionID,
                            context);

                int commissionCount =
                    commissions?
                        .Count(
                            commission =>
                                commission != null &&
                                string.Equals(
                                    commission.Status,
                                    ReferralCommissionStatus.Paid,
                                    StringComparison.OrdinalIgnoreCase))
                    ?? 0;

                history.Add(
                    new ReferralPayoutHistoryItem
                    {
                        PayoutBatchID =
                            redemption.RedemptionID,

                        PayoutTransactionID =
                            FormatValue.NotEmptyValue(
                                redemption.ProcessorPayoutID)
                                ? redemption.ProcessorPayoutID
                                : redemption.RedemptionID,

                        PaidDate =
                            redemption.PaidDate ??
                            redemption.LastUpdate,

                        Amount =
                            redemption.Amount,

                        Currency =
                            FormatValue.NotEmptyValue(
                                redemption.Currency)
                                ? redemption.Currency
                                : "USD",

                        CommissionCount =
                            commissionCount > 0
                                ? commissionCount
                                : 1,

                        Status =
                            redemption.Status
                    });
            }

            return history
                .OrderByDescending(
                    item => item.PaidDate)
                .ToList();
        }

        public static async Task<List<ReferralRedemption>> GetByReferrerAccountIDAsync(
           string referrerAccountID,
           ILambdaContext context)
        {
            if (FormatValue.EmptyValue(referrerAccountID))
                return new List<ReferralRedemption>();

            var db = Utility.Model.PocoDynamoFactory.GetClient(context);

            var request = new QueryRequest
            {
                TableName = "ReferralRedemption",
                IndexName = "ReferrerAccountID-index",
                KeyConditionExpression = "ReferrerAccountID = :referrerAccountID",
                ExpressionAttributeValues = new Dictionary<string, AttributeValue>
                {
                    [":referrerAccountID"] = new AttributeValue
                    {
                        S = referrerAccountID
                    }
                }
            };

            var results = new List<ReferralRedemptionDb>();

            var table = db.GetTableMetadata<ReferralRedemptionDb>();

            Dictionary<string, AttributeValue> lastKey = null;

            do
            {
                request.ExclusiveStartKey = lastKey;

                var response = await db.DynamoDb.QueryAsync(request);

                if (response?.Items != null)
                {
                    foreach (var item in response.Items)
                    {
                        try
                        {
                            var obj =
                                db.Converters
                                  .FromAttributeValues<ReferralRedemptionDb>(
                                      table,
                                      item);

                            if (obj != null)
                                results.Add(obj);
                        }
                        catch (Exception ex)
                        {
                            context.Logger.LogLine(
                                $"Referral redemption mapping error: {ex}");
                        }
                    }
                }

                lastKey = response.LastEvaluatedKey;

            } while (lastKey != null && lastKey.Count > 0);

            return ConvertToModel(
                results
                    .OrderByDescending(x => x.CreateDate)
                    .ToList());
        }

        public static List<ReferralRedemption> ConvertToModel(
            List<ReferralRedemptionDb> dbList)
        {
            if (dbList == null)
                return new List<ReferralRedemption>();

            return dbList.Select(db => new ReferralRedemption
            {
                RedemptionID = db.RedemptionID,
                ReferrerAccountID = db.ReferrerAccountID,
                Amount = db.Amount,
                Status = db.Status,
                Currency = db.Currency,
                CreateDate = db.CreateDate,
                LastUpdate = db.LastUpdate,
                PaidDate = db.PaidDate,
                Notes = db.Notes
            }).ToList();
        }

        public static async Task<decimal> GetPendingRedemptionAmountAsync(
            string referrerAccountID,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(referrerAccountID))
                return 0m;

            List<ReferralRedemption> redemptions =
                await GetByReferrerAccountIDAsync(
                    referrerAccountID,
                    context);

            decimal pendingAmount = redemptions
                .Where(x =>
                    x != null &&
                    !FormatValue.EmptyValue(x.Status) &&
                    (
                        x.Status.Equals(
                            ReferralRedemptionStatus.Requested,
                            StringComparison.OrdinalIgnoreCase) ||
                        x.Status.Equals(
                            ReferralRedemptionStatus.Processing,
                            StringComparison.OrdinalIgnoreCase) ||
                        x.Status.Equals(
                            ReferralRedemptionStatus.Approved,
                            StringComparison.OrdinalIgnoreCase)
                    ))
                .Sum(x => x.Amount);

            return Math.Max(
                0m,
                Math.Round(
                    pendingAmount,
                    2,
                    MidpointRounding.AwayFromZero));
        }

        private static async Task RollbackManualCollectionAsync(
            ReferralRedemptionDb redemption,
            bool redemptionCreated,
            bool commissionsReserved,
            ILambdaContext context)
        {
            if (redemption == null ||
                FormatValue.EmptyValue(redemption.RedemptionID))
                return;

            try
            {
                if (commissionsReserved)
                {
                    List<ReferralCommissionDb> rows =
                        await ReferralCommissionService.GetByRedemptionIDAsync(
                            redemption.RedemptionID,
                            context);

                    DateTime utcNow = DateTime.UtcNow;

                    foreach (ReferralCommissionDb row in rows)
                    {
                        if (row == null ||
                            FormatValue.EmptyValue(row.CommissionID))
                            continue;

                        if (!string.Equals(
                                row.Status,
                                ReferralCommissionStatus.Payable,
                                StringComparison.OrdinalIgnoreCase))
                            continue;

                        await DbCRUD<ReferralCommissionDb>.UpdateAsync(
                            row.CommissionID,
                            context,
                            put: () => new ReferralCommissionDb
                            {
                                Status = ReferralCommissionStatus.Available,
                                RedemptionID = DefaultValue.EMPTY_STRING,
                                RedemptionDate = null,
                                LastUpdate = utcNow,
                                UpdateDateEpochMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
                            });
                    }
                }

                if (redemptionCreated)
                {
                    await DbCRUD<ReferralRedemptionDb>.UpdateAsync(
                        redemption.RedemptionID,
                        context,
                        put: () => new ReferralRedemptionDb
                        {
                            Status = ReferralRedemptionStatus.Failed,
                            FailureReason = "Manual collection request rolled back due to processing error.",
                            FailedDate = DateTime.UtcNow,
                            LastUpdate = DateTime.UtcNow
                        });
                }
            }
            catch (Exception rollbackEx)
            {
                context?.Logger?.LogLine(
                    $"{OperationName}::RollbackManualCollectionAsync failed: {rollbackEx}");
            }
        }

        private static async Task<int> ReleasePayableCommissionsAsync(
            string redemptionID,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(redemptionID))
                return 0;

            List<ReferralCommissionDb> commissions =
                await ReferralCommissionService.GetByRedemptionIDAsync(
                    redemptionID,
                    context);

            if (commissions == null || commissions.Count == 0)
                return 0;

            DateTime utcNow = DateTime.UtcNow;
            long updateEpochMs =
                DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            int releasedCount = 0;

            foreach (ReferralCommissionDb commission in commissions)
            {
                if (commission == null ||
                    FormatValue.EmptyValue(commission.CommissionID))
                {
                    continue;
                }

                if (!string.Equals(
                        commission.Status,
                        ReferralCommissionStatus.Payable,
                        StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                await DbCRUD<ReferralCommissionDb>.UpdateAsync(
                    commission.CommissionID,
                    context,
                    put: () => new ReferralCommissionDb
                    {
                        Status = ReferralCommissionStatus.Available,
                        RedemptionID = DefaultValue.EMPTY_STRING,
                        RedemptionDate = null,
                        LastUpdate = utcNow,
                        UpdateDateEpochMs = updateEpochMs
                    });

                releasedCount++;
            }

            context?.Logger?.LogLine(
                $"{OperationName}::ReleasePayableCommissionsAsync: " +
                $"ReleasedCount={releasedCount}, " +
                $"RedemptionID={redemptionID}");

            return releasedCount;
        }

        public static async Task<List<ReferralRedemptionDb>>
            GetRedemptionDbByReferrerAccountIDAsync(
                string referrerAccountID,
                ILambdaContext context)
        {
            if (FormatValue.EmptyValue(referrerAccountID))
            {
                return new List<ReferralRedemptionDb>();
            }

            var db =
                Utility.Model.PocoDynamoFactory
                    .GetClient(context);

            var request =
                new QueryRequest
                {
                    TableName =
                        "ReferralRedemption",

                    IndexName =
                        "ReferrerAccountID-index",

                    KeyConditionExpression =
                        "ReferrerAccountID = :referrerAccountID",

                    ExpressionAttributeValues =
                        new Dictionary<string, AttributeValue>
                        {
                            [":referrerAccountID"] =
                                new AttributeValue
                                {
                                    S = referrerAccountID
                                }
                        }
                };

            var results =
                new List<ReferralRedemptionDb>();

            var table =
                db.GetTableMetadata<
                    ReferralRedemptionDb>();

            Dictionary<string, AttributeValue> lastKey =
                null;

            do
            {
                request.ExclusiveStartKey =
                    lastKey;

                QueryResponse response =
                    await db.DynamoDb.QueryAsync(
                        request);

                if (response?.Items != null)
                {
                    foreach (
                        Dictionary<string, AttributeValue> item
                        in response.Items)
                    {
                        try
                        {
                            ReferralRedemptionDb redemption =
                                db.Converters
                                    .FromAttributeValues<
                                        ReferralRedemptionDb>(
                                            table,
                                            item);

                            if (redemption != null)
                            {
                                results.Add(
                                    redemption);
                            }
                        }
                        catch (Exception ex)
                        {
                            context?.Logger?.LogLine(
                                $"Referral redemption mapping error: {ex}");
                        }
                    }
                }

                lastKey =
                    response?.LastEvaluatedKey;

            } while (
                lastKey != null &&
                lastKey.Count > 0);

            return results
                .OrderByDescending(
                    redemption =>
                        redemption.PaidDate ??
                        redemption.LastUpdate)
                .ToList();
        }
    }
}