using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Referral.Model
{
    public static class ReferralBalanceService
    {
        private const string OperationName = "ReferralBalanceService";

        private static decimal RoundMoney(decimal amount)
            => Math.Round(amount, 2, MidpointRounding.AwayFromZero);

        private static string NormalizeCurrency(string currency)
            => string.IsNullOrWhiteSpace(currency) ? "USD" : currency.Trim().ToUpperInvariant();

        private static string NormalizeRunway(string runway)
            => string.IsNullOrWhiteSpace(runway) ? "" : runway.Trim();

        private static string NormalizeReferrer(string referrerAccountID)
            => string.IsNullOrWhiteSpace(referrerAccountID) ? "" : referrerAccountID.Trim();

        private static void ValidateReferrer(string operation, string referrerAccountID)
        {
            if (FormatValue.EmptyValue(referrerAccountID))
            {
                throw ResponseStatusFactory.BadRequest(
                    $"{OperationName}::{operation} - ReferrerAccountID is required.");
            }
        }

        private static void ValidateRunway(string operation, string runway)
        {
            if (FormatValue.EmptyValue(runway))
            {
                throw ResponseStatusFactory.BadRequest(
                    $"{OperationName}::{operation} - Runway is required.");
            }
        }

        private static void ValidatePositiveAmount(string operation, decimal amount)
        {
            if (amount <= 0)
            {
                throw ResponseStatusFactory.BadRequest(
                    $"{OperationName}::{operation} - Amount must be greater than zero.");
            }
        }

        public static void Normalize(ReferralBalanceDb row)
        {
            row.Currency = string.IsNullOrWhiteSpace(row.Currency)
                ? "USD"
                : row.Currency.Trim().ToUpperInvariant();

            row.ReferrerAccountID ??= "";

            if (string.IsNullOrWhiteSpace(row.ReferralBalanceID))
            {
                row.ReferralBalanceID = BuildID(row.ReferrerAccountID, row.Currency);
            }

            row.LastUpdate = DateTime.UtcNow;
        }


        private static ReferralBalanceDb Save(ReferralBalanceDb row, ILambdaContext context)
        {
            Normalize(row);
            DbCRUD<ReferralBalanceDb>.CreateAsync(row, context).GetAwaiter().GetResult();
            return row;
        }

        public static async Task<ReferralBalanceDb> GetOrCreateAsync(
            string referrerAccountID,
            string runway,
            ILambdaContext context,
            string currency = "USD")
        {
            if (string.IsNullOrWhiteSpace(referrerAccountID))
                throw new ArgumentException("referrerAccountID is required", nameof(referrerAccountID));

            currency = string.IsNullOrWhiteSpace(currency)
                ? "USD"
                : currency.Trim().ToUpperInvariant();

            var referralBalanceID = BuildID(referrerAccountID, currency);

            var existing = await DbCRUD<ReferralBalanceDb>.ReadAsync(referralBalanceID, context);

            if (existing != null && !string.IsNullOrWhiteSpace(existing.ReferralBalanceID))
                return existing;

            var balance = new ReferralBalanceDb
            {
                ReferralBalanceID = referralBalanceID,
                ReferrerAccountID = referrerAccountID,
                Currency = currency,
                Runway = runway,
                CreateDate = DateTime.UtcNow,
                LastUpdate = DateTime.UtcNow
            };

            Normalize(balance);

            await DbCRUD<ReferralBalanceDb>.CreateAsync(balance, context);

            return balance;
        }

        public static async Task<ReferralBalanceDb> AddPendingAsync(
            string referrerAccountID,
            decimal amount,
            ILambdaContext context,
            string currency = "USD",
            string commissionID = "")
        {
            const string operation = "AddPendingAsync";

            try
            {
                ValidateReferrer(operation, referrerAccountID);
                ValidatePositiveAmount(operation, amount);

                string runway = AWSBaseClass.GetAlias(context);

                ReferralBalanceDb row = await GetOrCreateAsync(
                    referrerAccountID: referrerAccountID,
                    runway: runway,
                    context: context,
                    currency: currency);

                row.PendingAmount = RoundMoney(row.PendingAmount + amount);
                row.LifetimeEarnedAmount = RoundMoney(row.LifetimeEarnedAmount + amount);
                row.PendingCount += 1;

                if (!string.IsNullOrWhiteSpace(commissionID))
                    row.LastCommissionID = commissionID;

                row.LastUpdate = DateTime.UtcNow;

                await DbCRUD<ReferralBalanceDb>.UpdateAsync(row.ReferralBalanceID, context, put: () =>
                     new ReferralBalanceDb
                     {
                         PendingAmount = row.PendingAmount,
                         LifetimeEarnedAmount = row.LifetimeEarnedAmount,
                         PendingCount = row.PendingCount,
                         LastCommissionID = row.LastCommissionID,
                         LastUpdate = row.LastUpdate
                     });

                return row;
            }
            catch (ResponseStatusException)
            {
                throw;
            }
            catch (Exception ex)
            {
                context?.Logger?.LogLine($"{OperationName}::{operation} failed: {ex}");
                throw ResponseStatusFactory.Failed(
                    $"{OperationName}::{operation} encountered an error.");
            }
        }

        public static async Task<ReferralBalanceDb> MovePendingToAvailableAsync(
            string referrerAccountID,
            decimal amount,
            int count,
            ILambdaContext context,
            string currency = "USD")
        {
            const string operation = "MovePendingToAvailable";

            try
            {
                ValidateReferrer(operation, referrerAccountID);
                ValidatePositiveAmount(operation, amount);

                string runway = AWSBaseClass.GetAlias(context);
                var row = await GetOrCreateAsync(referrerAccountID, runway, context, currency);

                int safeCount = Math.Max(0, count);

                row.PendingAmount = RoundMoney(Math.Max(0m, row.PendingAmount - amount));
                row.AvailableAmount = RoundMoney(row.AvailableAmount + amount);
                row.PendingCount = Math.Max(0, row.PendingCount - safeCount);
                row.AvailableCount += safeCount;
                row.LastUpdate = DateTime.UtcNow;

                return Save(row, context);
            }
            catch (ResponseStatusException)
            {
                throw;
            }
            catch (Exception ex)
            {
                context?.Logger?.LogLine($"{OperationName}::{operation} failed:");
                context?.Logger?.LogLine(ex.ToString());

                throw ResponseStatusFactory.Failed(
                    $"{OperationName}::{operation} encountered an error.");
            }
        }

        public static async Task<ReferralBalanceDb> RedeemAsync(
            string referrerAccountID,
            decimal amount,
            int count,
            ILambdaContext context,
            string currency = "USD")
        {
            const string operation = "Redeem";

            try
            {
                ValidateReferrer(operation, referrerAccountID);
                ValidatePositiveAmount(operation, amount);

                string runway = AWSBaseClass.GetAlias(context);
                var row = await GetOrCreateAsync(referrerAccountID, runway, context, currency);

                int safeCount = Math.Max(0, count);

                row.AvailableAmount = RoundMoney(Math.Max(0m, row.AvailableAmount - amount));
                row.RedeemedAmount = RoundMoney(row.RedeemedAmount + amount);
                row.AvailableCount = Math.Max(0, row.AvailableCount - safeCount);
                row.RedeemedCount += safeCount;
                row.LastUpdate = DateTime.UtcNow;

                return Save(row, context);
            }
            catch (ResponseStatusException)
            {
                throw;
            }
            catch (Exception ex)
            {
                context?.Logger?.LogLine($"{OperationName}::{operation} failed:");
                context?.Logger?.LogLine(ex.ToString());

                throw ResponseStatusFactory.Failed(
                    $"{OperationName}::{operation} encountered an error.");
            }
        }

        public static async Task<ReferralBalanceDb> ReversePendingAsync(
            string referrerAccountID,
            decimal amount,
            int count,
            ILambdaContext context,
            string currency = "USD")
        {
            const string operation = "ReversePending";

            try
            {
                ValidateReferrer(operation, referrerAccountID);
                ValidatePositiveAmount(operation, amount);

                string runway = AWSBaseClass.GetAlias(context);
                var row = await GetOrCreateAsync(referrerAccountID, runway, context, currency);

                int safeCount = Math.Max(0, count);

                row.PendingAmount = RoundMoney(Math.Max(0m, row.PendingAmount - amount));
                row.ReversedAmount = RoundMoney(row.ReversedAmount + amount);
                row.PendingCount = Math.Max(0, row.PendingCount - safeCount);
                row.ReversedCount += safeCount;
                row.LastUpdate = DateTime.UtcNow;

                return Save(row, context);
            }
            catch (ResponseStatusException)
            {
                throw;
            }
            catch (Exception ex)
            {
                context?.Logger?.LogLine($"{OperationName}::{operation} failed:");
                context?.Logger?.LogLine(ex.ToString());

                throw ResponseStatusFactory.Failed(
                    $"{OperationName}::{operation} encountered an error.");
            }
        }

        public static async Task<ReferralBalanceDb> ReverseAvailableAsync(
            string referrerAccountID,
            decimal amount,
            int count,
            ILambdaContext context,
            string currency = "USD")
        {
            const string operation = "ReverseAvailable";

            try
            {
                ValidateReferrer(operation, referrerAccountID);
                ValidatePositiveAmount(operation, amount);

                string runway = AWSBaseClass.GetAlias(context);
                var row = await GetOrCreateAsync(referrerAccountID, runway, context, currency);

                int safeCount = Math.Max(0, count);

                row.AvailableAmount = RoundMoney(Math.Max(0m, row.AvailableAmount - amount));
                row.ReversedAmount = RoundMoney(row.ReversedAmount + amount);
                row.AvailableCount = Math.Max(0, row.AvailableCount - safeCount);
                row.ReversedCount += safeCount;
                row.LastUpdate = DateTime.UtcNow;

                return Save(row, context);
            }
            catch (ResponseStatusException)
            {
                throw;
            }
            catch (Exception ex)
            {
                context?.Logger?.LogLine($"{OperationName}::{operation} failed:");
                context?.Logger?.LogLine(ex.ToString());

                throw ResponseStatusFactory.Failed(
                    $"{OperationName}::{operation} encountered an error.");
            }
        }

        public static async Task<ReferralBalanceDb> AdjustAvailableAsync(
            string referrerAccountID,
            decimal delta,
            ILambdaContext context,
            string currency = "USD")
        {
            const string operation = "AdjustAvailable";

            try
            {
                ValidateReferrer(operation, referrerAccountID);

                if (delta == 0)
                {
                    throw ResponseStatusFactory.BadRequest(
                        $"{OperationName}::{operation} - Delta amount cannot be zero.");
                }

                string runway = AWSBaseClass.GetAlias(context);
                var row = await GetOrCreateAsync(referrerAccountID, runway, context, currency);

                row.AvailableAmount = RoundMoney(Math.Max(0m, row.AvailableAmount + delta));
                row.LastUpdate = DateTime.UtcNow;

                return Save(row, context);
            }
            catch (ResponseStatusException)
            {
                throw;
            }
            catch (Exception ex)
            {
                context?.Logger?.LogLine($"{OperationName}::{operation} failed:");
                context?.Logger?.LogLine(ex.ToString());

                throw ResponseStatusFactory.Failed(
                    $"{OperationName}::{operation} encountered an error.");
            }
        }

        public static async Task<ReferralBalanceDb> MoveAvailableToRedeemedAsync(
            string referrerAccountID,
            decimal amount,
            int count,
            string runway,
            ILambdaContext context,
            string currency = "USD")
        {
            ValidateRunway("MoveAvailableToRedeemed", runway);

            var row = await GetOrCreateAsync(referrerAccountID, runway, context, currency);

            int safeCount = Math.Max(0, count);

            row.AvailableAmount = RoundMoney(Math.Max(0m, row.AvailableAmount - amount));
            row.RedeemedAmount = RoundMoney(row.RedeemedAmount + amount);
            row.AvailableCount = Math.Max(0, row.AvailableCount - safeCount);
            row.RedeemedCount += safeCount;
            row.LastUpdate = DateTime.UtcNow;

            return Save(row, context);
        }

        public static async Task<ReferralBalanceDb> MoveRedeemedToPaidAsync(
            string referrerAccountID,
            decimal amount,
            string runway,
            ILambdaContext context,
            string currency = "USD")
        {
            return await GetOrCreateAsync(referrerAccountID, runway, context, currency);
        }

        public static async Task<ReferralBalanceDb> ReversePendingAsync(
            string referrerAccountID,
            decimal amount,
            int count,
            string runway,
            ILambdaContext context,
            string currency = "USD")
        {
            ValidateRunway("ReversePending", runway);

            var row = await GetOrCreateAsync(referrerAccountID, runway, context, currency);

            int safeCount = Math.Max(0, count);

            row.PendingAmount = RoundMoney(Math.Max(0m, row.PendingAmount - amount));
            row.ReversedAmount = RoundMoney(row.ReversedAmount + amount);
            row.PendingCount = Math.Max(0, row.PendingCount - safeCount);
            row.ReversedCount += safeCount;
            row.LastUpdate = DateTime.UtcNow;

            return Save(row, context);
        }

        public static async Task<ReferralBalanceDb> ReverseAvailableAsync(
            string referrerAccountID,
            decimal amount,
            int count,
            string runway,
            ILambdaContext context,
            string currency = "USD")
        {
            ValidateRunway("ReverseAvailable", runway);

            var row = await GetOrCreateAsync(referrerAccountID, runway, context, currency);

            int safeCount = Math.Max(0, count);

            row.AvailableAmount = RoundMoney(Math.Max(0m, row.AvailableAmount - amount));
            row.ReversedAmount = RoundMoney(row.ReversedAmount + amount);
            row.AvailableCount = Math.Max(0, row.AvailableCount - safeCount);
            row.ReversedCount += safeCount;
            row.LastUpdate = DateTime.UtcNow;

            return Save(row, context);
        }

        public static async Task<ReferralBalanceDb> AdjustAvailableAsync(
            string referrerAccountID,
            decimal amountDelta,
            string runway,
            ILambdaContext context,
            string currency = "USD")
        {
            ValidateRunway("AdjustAvailable", runway);

            var row = await GetOrCreateAsync(referrerAccountID, runway, context, currency);

            row.AvailableAmount = RoundMoney(Math.Max(0m, row.AvailableAmount + amountDelta));
            row.LastUpdate = DateTime.UtcNow;

            return Save(row, context);
        }

        // Builder
        public static string BuildID(string referrerAccountID, string currency = "USD")
        {
            currency = string.IsNullOrWhiteSpace(currency)
                ? "USD"
                : currency.Trim().ToUpperInvariant();

            return $"{referrerAccountID}#{currency}";
        }

        public static async Task MoveRedeemedToAvailableAsync(
            string referrerAccountID,
            decimal amount,
            int count,
            string runway,
            ILambdaContext context,
            string currency = "USD")
        {
            const string operation = "MoveRedeemedToAvailableAsync";

            if (FormatValue.EmptyValue(referrerAccountID))
            {
                throw ResponseStatusFactory.BadRequest(
                    $"{operation} - referrerAccountID is required.");
            }

            if (amount <= 0)
            {
                throw ResponseStatusFactory.BadRequest(
                    $"{operation} - amount must be greater than zero.");
            }

            if (count <= 0)
            {
                throw ResponseStatusFactory.BadRequest(
                    $"{operation} - count must be greater than zero.");
            }

            currency = string.IsNullOrWhiteSpace(currency)
                ? "USD"
                : currency.Trim().ToUpperInvariant();

            runway = string.IsNullOrWhiteSpace(runway)
                ? AWSBaseClass.GetAlias(context)
                : runway.Trim();

            ReferralBalanceDb balance =
                await GetOrCreateAsync(
                    referrerAccountID,
                    runway,
                    context);

            if (balance == null)
            {
                throw ResponseStatusFactory.Failed(
                    $"{operation} - unable to load referral balance.");
            }

            decimal redeemedAmount =
                Math.Max(0m, balance.RedeemedAmount);

            int redeemedCount =
                (int) Math.Max(0, balance.RedeemedCount);

            decimal moveAmount =
                Math.Min(
                    Math.Round(
                        amount,
                        2,
                        MidpointRounding.AwayFromZero),
                    redeemedAmount);

            int moveCount =
                Math.Min(
                    count,
                    redeemedCount);

            DateTime utcNow = DateTime.UtcNow;

            await DbCRUD<ReferralBalanceDb>.UpdateAsync(
                balance.ReferralBalanceID,
                context,
                put: () => new ReferralBalanceDb
                {
                    AvailableAmount =
                        Math.Round(
                            balance.AvailableAmount + moveAmount,
                            2,
                            MidpointRounding.AwayFromZero),

                    AvailableCount =
                        balance.AvailableCount + moveCount,

                    RedeemedAmount =
                        Math.Round(
                            redeemedAmount - moveAmount,
                            2,
                            MidpointRounding.AwayFromZero),

                    RedeemedCount =
                        redeemedCount - moveCount,

                    LastUpdate =
                        utcNow
                });

            context?.Logger?.LogLine(
                $"{nameof(ReferralBalanceService)}::{operation}: " +
                $"Moved redeemed balance back to available. " +
                $"ReferrerAccountID={referrerAccountID}, " +
                $"Amount={moveAmount}, " +
                $"Count={moveCount}, " +
                $"Runway={runway}, " +
                $"Currency={currency}");
        }
    }
}