using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Amazon.Lambda.Model;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Processor.Model;
using ScanPay.Referral.Model;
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
    public static class ReferralCommissionService
    {
        private const string OperationName = "ReferralCommissionService";
        private static readonly AmazonDynamoDBClient DbClient = new AmazonDynamoDBClient();

        private static PocoDynamo CreateDb()
        {
            return new PocoDynamo(DbClient);
        }

        public static async Task<ReferralCommissionDb> ProcessDonationCommissionAsync(
            ProcessDonationCommissionRequest request,
            ILambdaContext context)
        {
            const string operation = "ReferralCommissionService.ProcessDonationCommissionAsync";

            if (request == null)
                throw new Exception($"{operation} - request is required.");

            if (FormatValue.EmptyValue(request.SourceTransactionID))
                throw new Exception($"{operation} - SourceTransactionID is required.");

            if (request.PlatformFeeAmount <= 0)
            {
                Logger.Info($"{operation}: PlatformFeeAmount <= 0. Skipping commission.", context);
                return null;
            }

            string runway = AWSBaseClass.GetAlias(context);

            if (FormatValue.EmptyValue(runway))
            {
                Logger.Info($"{operation}: runway is empty. Skipping commission.", context);
                return null;
            }

            ReferralAttributionDb attribution = ReferralAttributionService.GetById(
                attributionID: request.RefereeAccountID,
                context: context);

            if (attribution == null)
            {
                Logger.Info($"{operation}: No referral attribution found. RefereeAccountID={request.RefereeAccountID}", context);
                return null;
            }

            if (FormatValue.EmptyValue(attribution.ProgramID))
            {
                Logger.Info($"{operation}: Attribution has no ProgramID. RefereeAccountID={request.RefereeAccountID}", context);
                return null;
            }

            var db = CreateDb();

            ReferralProgramDb programDb = db.GetItem<ReferralProgramDb>(attribution.ProgramID);

            if (programDb == null)
            {
                Logger.Info($"{operation}: Referral program not found. ProgramID={attribution.ProgramID}", context);
                return null;
            }

            ProgramAttributes attributes = programDb.CodeAttributes;

            if (attributes == null)
            {
                Logger.Info($"{operation}: Program CodeAttributes is null. ProgramID={attribution.ProgramID}", context);
                return null;
            }

            string commissionType =
                string.IsNullOrWhiteSpace(attributes.ReferrerCommissionType)
                    ? "platform-fee"
                    : attributes.ReferrerCommissionType.Trim().ToLowerInvariant();

            decimal commissionValue = attributes.ReferrerCommissionValue;
                      
            long holdDays = await ReferralOperation.GetPayoutHoldPeriodAsync(attribution.ReferrerID, context);

            Logger.Info(
                $"{operation}: Commission config. " +
                $"ProgramID={attribution.ProgramID}, " +
                $"ProgramName={programDb.Name}, " +
                $"CommissionType={commissionType}, " +
                $"CommissionValue={commissionValue}, " +
                $"GrossAmount={request.GrossAmount}, " +
                $"PlatformFeeAmount={request.PlatformFeeAmount}",
                context);

            if (commissionValue <= 0)
            {
                Logger.Info($"{operation}: ReferrerCommissionValue <= 0. Skipping commission.", context);
                return null;
            }

            ReferralCommissionDb existing = GetBySourceTransactionID(
                sourceTransactionID: request.SourceTransactionID,
                context: context);

            if (existing != null)
            {
                Logger.Info(
                    $"{operation}: Existing commission found. CommissionID={existing.CommissionID}",
                    context);

                return existing;
            }

            decimal commissionAmount = ReferralCommissionCalculator.CalculateAmount(
                commissionType: commissionType,
                commissionValue: commissionValue,
                grossAmount: request.GrossAmount,
                platformFeeAmount: request.PlatformFeeAmount);

            commissionAmount = RoundMoney(commissionAmount);

            Logger.Info(
                $"{operation}: Commission calculated. " +
                $"CommissionType={commissionType}, " +
                $"CommissionValue={commissionValue}, " +
                $"CommissionAmount={commissionAmount}",
                context);

            if (commissionAmount <= 0)
            {
                Logger.Info($"{operation}: CommissionAmount <= 0. Skipping create.", context);
                return null;
            }

            DateTime utcNow = DateTime.UtcNow;

            string currency = string.IsNullOrWhiteSpace(request.Currency)
                ? "USD"
                : request.Currency.Trim().ToUpperInvariant();

            string transactionNumber = "";
            TransactionAmountDb dbTransaction = await DbCRUD<TransactionAmountDb>.ReadAsync(request.SourceTransactionID, context);
            if (FormatValue.NotNull(dbTransaction))
            {
                transactionNumber = dbTransaction.TransactionNumber;
            }

            string orgName = "";
            OrganizationDb dbOrg = await DbCRUD<OrganizationDb>.ReadAsync(attribution.RefereeID, context);
            if (FormatValue.NotNull(dbOrg) && FormatValue.NotEmptyValue(dbOrg.DisplayName))
            {
                orgName = dbOrg.DisplayName;
            }

            var row = new ReferralCommissionDb
            {
                CommissionID = FormatValue.NewID(),

                CommissionType = commissionType,

                ProgramID = attribution.ProgramID,
                ProgramName = programDb.Name,
                ProgramCode = programDb.ProgramCode,

                ReferrerAccountID = attribution.ReferrerID,
                RefereeAccountID = attribution.RefereeID,
                RefereeAccountName = orgName,

                SourceTransactionID = request.SourceTransactionID,
                SourceTransactionNumber = transactionNumber,
                SourceTransactionType = request.SourceTransactionType ?? DefaultValue.EMPTY_STRING,
                SourceTransactionTypeID = request.SourceTransactionTypeID ?? DefaultValue.EMPTY_STRING,

                BillingCycleNumber = 0,

                GrossAmount = RoundMoney(request.GrossAmount),
                PlatformFeeAmount = RoundMoney(request.PlatformFeeAmount),
                CommissionAmount = commissionAmount,
                CommissionRate = commissionValue / 100,
                Currency = currency,

                Status = ReferralCommissionStatus.Pending,

                EarnedDate = utcNow,
                AvailableDate = utcNow.AddDays(holdDays),

                ReversalTransactionID = DefaultValue.EMPTY_STRING,

                CreateDate = utcNow,
                LastUpdate = utcNow,

                Runway = runway,

                JournalTransactionID = request.SourceTransactionID,
                ReferralCode = attribution.ReferralCode,
            };

            Logger.Info(
                $"{operation}: Creating ReferralCommission. " +
                $"CommissionID={row.CommissionID}, " +
                $"ReferrerAccountID={row.ReferrerAccountID}, " +
                $"RefereeAccountID={row.RefereeAccountID}, " +
                $"CommissionType={row.CommissionType}, " +
                $"CommissionAmount={row.CommissionAmount}, " +
                $"Currency={row.Currency}",
                context);

            if (!await CanCreateCommissionAsync(row, context)) return null;
            await DbCRUD<ReferralCommissionDb>.CreateAsync(row, context);

            row =
                await ApplyPayoutPolicyAsync(
                    row,
                    context);

            await ReferralBalanceService.AddPendingAsync(
                referrerAccountID: row.ReferrerAccountID,
                amount: row.CommissionAmount,
                context: context,
                currency: row.Currency,
                commissionID: row.CommissionID);

            CreateCommissionAccrualTransaction(row, context);

            Logger.Info(
                $"{operation}: Referral commission created successfully. " +
                $"CommissionID={row.CommissionID}, " +
                $"EligibilityStatus={row.EligibilityStatus}, " +
                $"EligibilityReason={row.EligibilityReason}",
                context);

            return row;
        }

        public static ReferralCommissionDb GetById(
            string commissionID,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(commissionID))
                return null;

            var db = CreateDb();
            return db.GetItem<ReferralCommissionDb>(commissionID);
        }

        public static ReferralCommissionDb GetBySourceTransactionID(
            string sourceTransactionID,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(sourceTransactionID))
                return null;

            if (FormatValue.EmptyValue(AWSBaseClass.GetAlias(context)))
                return null;

            var db = CreateDb();

            List<ReferralCommissionDb> rows = db.ScanAll<ReferralCommissionDb>().ToList();

            return rows
                .Where(x => x != null)
                .Where(x => string.Equals(x.Runway, AWSBaseClass.GetAlias(context), StringComparison.OrdinalIgnoreCase))
                .Where(x => x.SourceTransactionID == sourceTransactionID)
                .OrderByDescending(x => x.CreateDate)
                .FirstOrDefault();
        }

        public static async Task<ReferralCommissionDb> PromotePendingToAvailableAsync(
            string commissionID,
            ILambdaContext context)
        {
            const string operation = "PromotePendingToAvailableAsync";

            if (FormatValue.EmptyValue(commissionID))
                return null;

            ReferralCommissionDb existing =
                await DbCRUD<ReferralCommissionDb>.ReadAsync(
                    commissionID,
                    context);

            if (existing == null)
                return null;

            if (!string.Equals(
                    existing.Status,
                    ReferralCommissionStatus.Pending,
                    StringComparison.OrdinalIgnoreCase))
            {
                return existing;
            }

            DateTime utcNow = DateTime.UtcNow;

            existing = await ApplyPayoutPolicyAsync(existing, context);

            if (existing == null)
                return null;

            if (!string.Equals(
                    existing.Status,
                    ReferralCommissionStatus.Pending,
                    StringComparison.OrdinalIgnoreCase))
            {
                return existing;
            }

            if (!existing.AvailableDate.HasValue)
            {
                context?.Logger?.LogLine(
                    $"{operation}: Skipped. AvailableDate is missing. CommissionID={commissionID}");

                return existing;
            }

            if (existing.AvailableDate.Value > utcNow)
            {
                context?.Logger?.LogLine(
                    $"{operation}: Skipped. Hold period not completed. " +
                    $"CommissionID={commissionID}, AvailableDate={existing.AvailableDate:o}, UtcNow={utcNow:o}");

                return existing;
            }

            if (!string.Equals(
                    existing.EligibilityStatus,
                    ReferralCommissionStatus.Eligible,
                    StringComparison.OrdinalIgnoreCase))
            {
                context?.Logger?.LogLine(
                    $"{operation}: Skipped. Referral policy not satisfied. " +
                    $"CommissionID={commissionID}, EligibilityStatus={existing.EligibilityStatus}, " +
                    $"EligibilityReason={existing.EligibilityReason}");

                return existing;
            }

            DateTime updateTime = DefaultValue.UtcNow();
            long updateEpochMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            await DbCRUD<ReferralCommissionDb>.UpdateAsync(
                commissionID,
                context,
                put: () => new ReferralCommissionDb
                {
                    Status = ReferralCommissionStatus.Available,
                    EligibilityStatus = ReferralCommissionStatus.Eligible,
                    EligibilityReason = "Referral policy satisfied. Commission is now available for collection.",
                    LastUpdate = updateTime,
                    UpdateDateEpochMs = updateEpochMs
                });

            existing.Status = ReferralCommissionStatus.Available;
            existing.EligibilityStatus = ReferralCommissionStatus.Eligible;
            existing.EligibilityReason = "Referral policy satisfied. Commission is now available for collection.";
            existing.LastUpdate = updateTime;
            existing.UpdateDateEpochMs = updateEpochMs;

            return existing;
        }

        public static async Task<ReferralCommissionDb> ReverseCommissionAsync(
            string commissionID,
            string reversalTransactionID,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(commissionID))
                throw new Exception($"{OperationName}::ReverseCommission - commissionID is required.");

            var db = CreateDb();
            ReferralCommissionDb row = db.GetItem<ReferralCommissionDb>(commissionID);

            if (row == null)
                return null;

            if (row.Status == ReferralCommissionStatus.Reversed)
                return row;

            string priorStatus = row.Status ?? DefaultValue.EMPTY_STRING;

            row.Status = ReferralCommissionStatus.Reversed;
            row.ReversalTransactionID = reversalTransactionID ?? DefaultValue.EMPTY_STRING;
            row.LastUpdate = DateTime.UtcNow;

            db.PutItem(row);

            if (string.Equals(priorStatus, ReferralCommissionStatus.Pending, StringComparison.OrdinalIgnoreCase))
            {
                await ReferralBalanceService.ReversePendingAsync(
                    referrerAccountID: row.ReferrerAccountID,
                    amount: row.CommissionAmount,
                    count: 1,
                    runway: row.Runway,
                    context: context);
            }
            else if (string.Equals(priorStatus, ReferralCommissionStatus.Available, StringComparison.OrdinalIgnoreCase))
            {
                await ReferralBalanceService.ReverseAvailableAsync(
                    referrerAccountID: row.ReferrerAccountID,
                    amount: row.CommissionAmount,
                    count: 1,
                    context: context);
            }

            CreateCommissionReversalTransaction(row, context);

            return row;
        }

        public static List<ReferralCommissionDb> GetPendingAvailableToRelease(
            string runway,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(runway))
                throw new Exception($"{OperationName}::GetPendingAvailableToRelease - runway is required.");

            var db = CreateDb();
            List<ReferralCommissionDb> rows = db.ScanAll<ReferralCommissionDb>().ToList();
            DateTime utcNow = DateTime.UtcNow;

            return rows
                .Where(x => x != null)
                .Where(x => string.Equals(x.Runway, runway, StringComparison.OrdinalIgnoreCase))
                .Where(x => x.Status == ReferralCommissionStatus.Pending)
                .Where(x => x.AvailableDate.HasValue)
                .Where(x => x.AvailableDate.Value <= utcNow)
                .OrderBy(x => x.AvailableDate)
                .ToList();
        }

        private static void CreateCommissionAccrualTransaction(
            ReferralCommissionDb commission,
            ILambdaContext context)
        {
            if (commission == null)
                return;

            // TODO:
            // Hook into your PaymentTransactionDb creation logic here.
            //
            // Suggested values:
            // TransactionType   = ReferralTransactionType.ReferralCommissionAccrual
            // TransactionTypeID = commission.CommissionID
            // Amount            = commission.CommissionAmount
            // PayerAccountID    = AppConfigSettings.MASTER_ACCOUNT_ID
            // PayeeAccountID    = commission.ReferrerAccountID
        }

        private static void CreateCommissionReversalTransaction(
            ReferralCommissionDb commission,
            ILambdaContext context)
        {
            if (commission == null)
                return;

            // TODO:
            // Hook into your PaymentTransactionDb reversal creation logic here.
            //
            // Suggested values:
            // TransactionType   = ReferralTransactionType.ReferralCommissionReversal
            // TransactionTypeID = commission.CommissionID
            // Amount            = commission.CommissionAmount
        }

        private static decimal RoundMoney(decimal amount)
        {
            return Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        }

        public static async Task<ReferralCommissionDb> AwardSubscriptionCommissionAsync(
            AwardSubscriptionReferralCommissionRequest request,
            ILambdaContext context)
        {
            string runway = AWSBaseClass.GetAlias(context);

            if (request == null)
                throw new Exception($"{OperationName}::AwardSubscriptionCommission - request is required.");

            if (FormatValue.EmptyValue(request.SourceTransactionID))
                throw new Exception($"{OperationName}::AwardSubscriptionCommission - SourceTransactionID is required.");

            if (FormatValue.EmptyValue(request.RefereeID))
                throw new Exception($"{OperationName}::AwardSubscriptionCommission - RefereeID is required.");

            ReferralCommissionDb existing = GetBySourceTransactionID(
                request.SourceTransactionID,
                context);

            if (existing != null)
                return existing;

            ReferralAttributionDb attribution =
                await DbCRUD<ReferralAttributionDb>.ReadAsync(request.RefereeID, context);

            if (attribution == null || FormatValue.EmptyValue(attribution.ProgramID))
                return null;

            var db = CreateDb();

            ReferralProgramDb program = db.GetItem<ReferralProgramDb>(attribution.ProgramID);

            if (program == null || program.CodeAttributes == null)
                return null;

            ProgramAttributes attributes = program.CodeAttributes;

            string commissionType = attributes.ReferrerCommissionType ?? DefaultValue.EMPTY_STRING;
            decimal commissionValue = attributes.ReferrerCommissionValue;
            long maxCycles = attributes.ReferrerPayoutFrequency;

            long holdDays = await ReferralOperation.GetPayoutHoldPeriodAsync(attribution.ReferrerID, context);

            if (FormatValue.EmptyValue(commissionType) || commissionValue <= 0)
                return null;

            AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(request.RefereeID, context);

            if (dbAccount == null)
                return null;

            string billingCycle = FormatValue.NotNull(dbAccount.SubscriptionInfo)
                ? dbAccount.SubscriptionInfo.BillingCycle
                : RecurringFrequency.FrequencyToString(RecurringFrequency.Frequency.Monthly);

            decimal subscriptionAmount = request.SubscriptionAmount;

            if (subscriptionAmount <= 0)
                return null;

            long currentPayoutCount = 0;

            if (FormatValue.NotNull(dbAccount.ReferralInfo))
                currentPayoutCount = dbAccount.ReferralInfo.ReferrerPayoutCount;

            SubscriptionCommissionCalculation calculation =
                ComputeSubscriptionCommission(
                    subscriptionFeePaid: subscriptionAmount,
                    billingCycle: billingCycle,
                    currentReferrerPayoutCount: currentPayoutCount,
                    programAttributes: attributes);

            if (calculation.CommissionAmount <= 0 ||
                calculation.CommissionableMonths <= 0)
                return null;

            long billingCycleNumber = currentPayoutCount + 1;

            if (!IsEligibleSubscriptionCycle(billingCycleNumber, maxCycles))
                return null;

            DateTime utcNow = DateTime.UtcNow;

            string orgName = DefaultValue.EMPTY_STRING;

            OrganizationDb dbOrg =
                await DbCRUD<OrganizationDb>.ReadAsync(attribution.RefereeID, context);

            if (FormatValue.NotNull(dbOrg))
                orgName = dbOrg.Name;

            string txn = DefaultValue.EMPTY_STRING;

            TransactionAmountDb dbTransaction =
                await DbCRUD<TransactionAmountDb>.ReadAsync(request.SourceTransactionID, context);

            if (FormatValue.NotNull(dbTransaction))
                txn = dbTransaction.TransactionNumber;

            var row = new ReferralCommissionDb
            {
                CommissionID = FormatValue.NewID(),
                CommissionType = ReferralCommissionType.Subscription,
                ReferralCode = attribution.ReferralCode,

                ProgramID = attribution.ProgramID,
                ReferrerAccountID = attribution.ReferrerID,
                RefereeAccountID = attribution.RefereeID,
                SubscriptionID = request.RefereeID,

                SourceTransactionID = request.SourceTransactionID,
                SourceTransactionType = "subscription",
                SourceTransactionNumber = txn,
                SourceTransactionTypeID = request.SourceTransactionTypeID ?? DefaultValue.EMPTY_STRING,

                BillingCycleNumber = billingCycleNumber,

                GrossAmount = RoundMoney(subscriptionAmount),
                PlatformFeeAmount = RoundMoney(0),

                BaseAmount = RoundMoney(calculation.CommissionBaseAmount),
                CommissionAmount = RoundMoney(calculation.CommissionAmount),
                CommissionRate = commissionType.Equals("percent", StringComparison.OrdinalIgnoreCase)
                    ? commissionValue / 100m
                    : 0m,

                Status = ReferralCommissionStatus.Pending,

                EarnedDate = utcNow,
                AvailableDate = utcNow.AddDays(holdDays),

                ReversalTransactionID = DefaultValue.EMPTY_STRING,

                CreateDate = utcNow,
                LastUpdate = utcNow,
                Runway = runway,

                RefereeAccountName = orgName,

                Notes = $"Subscription commission awarded for {calculation.CommissionableMonths} month(s). BillingCycle={billingCycle}."
            };

            if (!await CanCreateCommissionAsync(row, context)) return null;
            await DbCRUD<ReferralCommissionDb>.CreateAsync(row, context);

            row = await ApplyPayoutPolicyAsync(
                  row,
                  context);
            
            if (FormatValue.NotNull(dbAccount.ReferralInfo))
            {
                dbAccount.ReferralInfo.ReferrerPayoutCount = calculation.NewReferrerPayoutCount;

                await DbCRUD<AccountDb>.UpdateAsync(request.RefereeID, context, put: () =>
                    new AccountDb
                    {
                        ReferralInfo = dbAccount.ReferralInfo,
                        LastUpdate = DefaultValue.UtcNow()
                    });
            }

            await ReferralBalanceService.AddPendingAsync(
                referrerAccountID: row.ReferrerAccountID,
                amount: row.CommissionAmount,
                context: context);

            CreateCommissionAccrualTransaction(row, context);

            return row;
        }

        public static int GetNextBillingCycleNumber(
            string subscriptionID,
            ILambdaContext context)
        {
            string runway = AWSBaseClass.GetAlias(context);

            if (FormatValue.EmptyValue(runway))
                return 1;

            var db = CreateDb();

            List<ReferralCommissionDb> rows = db.ScanAll<ReferralCommissionDb>().ToList();

            int count = rows
                .Where(x => x != null)
                .Where(x => string.Equals(x.Runway, runway, StringComparison.OrdinalIgnoreCase))
                .Where(x => x.SubscriptionID == subscriptionID)
                .Where(x =>
                    x.Status == ReferralCommissionStatus.Pending ||
                    x.Status == ReferralCommissionStatus.Available ||
                    x.Status == ReferralCommissionStatus.Redeemed ||
                    x.Status == ReferralCommissionStatus.Paid)
                .Count();

            return count + 1;
        }

        public static bool IsEligibleSubscriptionCycle(long billingCycleNumber, long maxCycles)
        {
            if (maxCycles == 0)
                return false;

            if (maxCycles < 0)
                return true;

            return billingCycleNumber <= maxCycles;
        }

        public static async Task<ReferralCommissionDb> AddSubscriptionCommissionAsync(
            string referrerAccountID,
            string refereeAccountID,
            string subscriptionID,
            string sourceTransactionID,
            string sourceTransactionTypeID,
            decimal subscriptionAmount,
            decimal commissionAmount,
            string programID,
            string programName,
            string currency,
            int billingCycleNumber,
            int holdDays,
            ILambdaContext context)
        {
            const string operation = "AddSubscriptionCommission";

            try
            {
                if (FormatValue.EmptyValue(referrerAccountID))
                    throw ResponseStatusFactory.BadRequest($"{operation} - referrerAccountID is required.");

                if (FormatValue.EmptyValue(refereeAccountID))
                    throw ResponseStatusFactory.BadRequest($"{operation} - refereeAccountID is required.");

                if (FormatValue.EmptyValue(sourceTransactionID))
                    throw ResponseStatusFactory.BadRequest($"{operation} - sourceTransactionID is required.");

                if (commissionAmount <= 0)
                    throw ResponseStatusFactory.BadRequest($"{operation} - commissionAmount must be greater than zero.");

                currency = string.IsNullOrWhiteSpace(currency)
                    ? "USD"
                    : currency.Trim().ToUpperInvariant();

                ReferralCommissionDb existing = GetBySourceTransactionID(
                    sourceTransactionID: sourceTransactionID,
                    context: context);

                if (existing != null)
                    return existing;

                DateTime utcNow = DateTime.UtcNow;
                string runway = AWSBaseClass.GetAlias(context);
                string organizationName = "";
                OrganizationDb dbOrg = await DbCRUD<OrganizationDb>.ReadAsync(refereeAccountID, context);
                if (FormatValue.NotNull(dbOrg))
                {
                    organizationName = dbOrg.Name;
                }

                decimal commissionValue = 0;
                ReferralProgram program = await DbCRUD<ReferralProgram>.ReadAsync(refereeAccountID, context);
                if (FormatValue.NotNull(program))
                {
                    ProgramAttributes attributes = program.CodeAttributes;
                    if (FormatValue.NotNull(attributes))
                    {
                        commissionValue = attributes.ReferrerCommissionValue;
                    }
                }

                string txn = "";
                TransactionAmountDb dbTransaction = await DbCRUD<TransactionAmountDb>.ReadAsync(refereeAccountID, context);
                if (FormatValue.NotNull(dbTransaction))
                {
                    txn = dbTransaction.TransactionNumber;
                }

                var row = new ReferralCommissionDb
                {
                    CommissionID = FormatValue.NewID(),

                    CommissionType = ReferralCommissionType.Subscription,

                    ProgramID = programID ?? DefaultValue.EMPTY_STRING,
                    ProgramName = programName ?? DefaultValue.EMPTY_STRING,

                    ReferrerAccountID = referrerAccountID,
                    RefereeAccountID = refereeAccountID,
                    RefereeAccountName = organizationName,

                    SubscriptionID = subscriptionID ?? DefaultValue.EMPTY_STRING,

                    SourceTransactionID = sourceTransactionID,
                    SourceTransactionType = "subscription",
                    SourceTransactionTypeID = sourceTransactionTypeID ?? DefaultValue.EMPTY_STRING,
                    SourceTransactionNumber = txn,

                    BillingCycleNumber = billingCycleNumber,

                    GrossAmount = RoundMoney(subscriptionAmount),
                    PlatformFeeAmount = 0m,
                    CommissionAmount = RoundMoney(commissionAmount),
                    CommissionRate = commissionValue / 100,
                    Currency = currency,

                    Status = ReferralCommissionStatus.Pending,
                    EarnedDate = utcNow,
                    AvailableDate = utcNow.AddDays(Math.Max(0, holdDays)),

                    ReversalTransactionID = DefaultValue.EMPTY_STRING,

                    CreateDate = utcNow,
                    LastUpdate = utcNow,
                    Runway = runway,
                };

                if (!await CanCreateCommissionAsync(row, context)) return null;
                await DbCRUD<ReferralCommissionDb>.CreateAsync(row, context);

                // Apply payout policy after commission is created.
                row =
                    await ApplyPayoutPolicyAsync(
                        row,
                        context);

                await ReferralBalanceService.AddPendingAsync(
                    referrerAccountID: row.ReferrerAccountID,
                    amount: row.CommissionAmount,
                    context: context,
                    currency: row.Currency,
                    commissionID: row.CommissionID);

                return row;
            }
            catch (ResponseStatusException)
            {
                throw;
            }
            catch (Exception ex)
            {
                context?.Logger?.LogLine($"{operation} failed: {ex}");
                throw ResponseStatusFactory.Failed($"{operation} encountered an error.");
            }
        }

        public static async Task<int> ReleaseAllAvailablePendingAsync(
            string runway,
            ILambdaContext context)
        {
            const string operation = "ReleaseAllAvailablePendingAsync";

            try
            {
                if (FormatValue.EmptyValue(runway))
                    throw ResponseStatusFactory.BadRequest($"{operation} - runway is required.");

                List<ReferralCommissionDb> rows = GetPendingAvailableToRelease(
                    runway: runway,
                    context: context);

                if (rows == null || rows.Count == 0)
                {
                    context?.Logger?.LogLine($"{OperationName}::{operation}: No pending commissions available to release. Runway={runway}");
                    return 0;
                }

                int updated = 0;
                int skipped = 0;

                foreach (ReferralCommissionDb row in rows)
                {
                    if (row == null || FormatValue.EmptyValue(row.CommissionID))
                    {
                        skipped++;
                        continue;
                    }

                    ReferralCommissionDb released = await PromotePendingToAvailableAsync(
                        commissionID: row.CommissionID,
                        context: context);

                    if (released != null &&
                        string.Equals(
                            released.Status,
                            ReferralCommissionStatus.Available,
                            StringComparison.OrdinalIgnoreCase))
                    {
                        updated++;
                    }
                    else
                    {
                        skipped++;

                        context?.Logger?.LogLine(
                            $"{OperationName}::{operation}: Commission not released. " +
                            $"CommissionID={row.CommissionID}, " +
                            $"Status={released?.Status ?? "null"}, " +
                            $"EligibilityStatus={released?.EligibilityStatus ?? "null"}, " +
                            $"EligibilityReason={released?.EligibilityReason ?? "null"}");
                    }
                }

                context?.Logger?.LogLine(
                    $"{OperationName}::{operation} completed. Runway={runway}, Released={updated}, Skipped={skipped}");

                return updated;
            }
            catch (ResponseStatusException)
            {
                throw;
            }
            catch (Exception ex)
            {
                context?.Logger?.LogLine($"{OperationName}::{operation} failed: {ex}");
                throw ResponseStatusFactory.Failed($"{operation} encountered an error.");
            }
        }

        public static async Task<List<ReferralCommission>> ConvertToModelAsync(List<ReferralCommissionDb> dbList, ILambdaContext context)
        {
            if (dbList == null)
                return new List<ReferralCommission>();

            List<ReferralCommission> commissions = dbList.Select(db => new ReferralCommission
            {
                CommissionID = db.CommissionID,
                ReferrerAccountID = db.ReferrerAccountID,
                RefereeAccountID = db.RefereeAccountID,
                RefereeAccountName = db.RefereeAccountName,
                ProgramID = db.ProgramID,
                ProgramName = db.ProgramName,

                SourceTransactionID = db.SourceTransactionID,
                SourceTransactionType = db.SourceTransactionType,
                SourceTransactionTypeID = db.SourceTransactionTypeID,
                SourceTransactionNumer = db.SourceTransactionNumber,

                CommissionType = db.CommissionType,
                Status = db.Status,

                CommissionAmount = db.CommissionAmount,
                CommissionRate = db.CommissionRate,
                GrossTransactionAmount = db.GrossAmount,
                Currency = db.Currency,

                EarnedDate = db.EarnedDate,
                AvailableDate = db.AvailableDate,
                PaidDate = db.PaidDate,

                CreateDate = db.CreateDate,
                LastUpdateDate = db.LastUpdate,

                Notes = db.Notes,
                PlatformFeeAmount = db.PlatformFeeAmount,
            }).ToList();

            if (commissions.Count > 0)
            {
                bool dirty = false;
                string orgName = "";
                string txn = "";
                string code = "";
                decimal commissionValue = 0m;

                for (int i = 0; i < commissions.Count; i++)
                {
                    dirty = false;
                    orgName = "";
                    txn = "";
                    code = "";
                    commissionValue = 0m;

                    if (FormatValue.EmptyValue(commissions[i].RefereeAccountName))
                    {
                        OrganizationDb dbOrg = await DbCRUD<OrganizationDb>.ReadAsync(commissions[i].RefereeAccountID, context);
                        if (FormatValue.NotNull(dbOrg))
                        {
                            orgName = dbOrg.Name;
                            dirty = true;
                            commissions[i].RefereeAccountName = orgName;
                        }
                    }

                    if (FormatValue.EmptyValue(commissions[i].SourceTransactionNumer))
                    {
                        TransactionAmountDb dbTransaction = await DbCRUD<TransactionAmountDb>.ReadAsync(commissions[i].SourceTransactionID, context);
                        if (FormatValue.NotNull(dbTransaction))
                        {
                            txn = dbTransaction.TransactionNumber;
                            dirty = true;
                            commissions[i].SourceTransactionNumer = txn;
                        }
                    }

                    if (commissions[i].CommissionRate == 0)
                    {
                        ReferralProgramDb dbProgram = await DbCRUD<ReferralProgramDb>.ReadAsync(commissions[i].ProgramID, context);
                        if (FormatValue.NotNull(dbProgram))
                        {
                            if (FormatValue.NotNull(dbProgram.CodeAttributes))
                            {
                                commissionValue = dbProgram.CodeAttributes.ReferrerCommissionValue;
                                dirty = true;
                                commissions[i].CommissionRate = commissionValue;
                            }
                        }
                    }

                    if (FormatValue.EmptyValue(commissions[i].ProgramCode))
                    {
                        ReferralProgramDb dbProgram = await DbCRUD<ReferralProgramDb>.ReadAsync(commissions[i].ProgramID, context);
                        if (FormatValue.NotNull(dbProgram))
                        {
                            code = dbProgram.ProgramCode;
                            dirty = true;
                            commissions[i].ProgramCode = dbProgram.ProgramCode;
                        }
                    }

                    if (dirty)
                    {
                        // update commission table
                        await DbCRUD<ReferralCommissionDb>.UpdateAsync(commissions[i].CommissionID, context, put: () => new ReferralCommissionDb
                        {
                            RefereeAccountName = FormatValue.NotEmptyValue(orgName) ? orgName : commissions[i].RefereeAccountName,
                            SourceTransactionNumber = FormatValue.NotEmptyValue(txn) ? txn : commissions[i].SourceTransactionNumer,
                            ProgramCode = FormatValue.NotEmptyValue(code) ? code : commissions[i].ProgramCode
                        });
                    }
                }
            }

            return commissions;
        }

        public static async Task<List<ReferralCommission>> GetByCommissionsAsync(
            string referrerAccountID,
            string status,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(referrerAccountID))
                return new List<ReferralCommission>();

            var normalizedStatus = FormatValue.EmptyValue(status)
                ? "all"
                : status.Trim().ToLowerInvariant();

            var db = Utility.Model.PocoDynamoFactory.GetClient(context);

            var request = new QueryRequest
            {
                TableName = "ReferralCommission", // verify this
                IndexName = "ReferrerAccountID-index", // verify this
                KeyConditionExpression = "ReferrerAccountID = :referrerAccountID",
                ExpressionAttributeValues = new Dictionary<string, AttributeValue>
                {
                    [":referrerAccountID"] = new AttributeValue { S = referrerAccountID }
                }
            };

            if (normalizedStatus != "all")
            {
                request.FilterExpression = "#status = :status";
                request.ExpressionAttributeNames = new Dictionary<string, string>
                {
                    ["#status"] = "Status"
                };
                request.ExpressionAttributeValues[":status"] = new AttributeValue { S = normalizedStatus };
            }

            var results = new List<ReferralCommissionDb>();

            var table = db.GetTableMetadata<ReferralCommissionDb>(); // REQUIRED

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
                            var obj = db.Converters.FromAttributeValues<ReferralCommissionDb>(table, item);

                            if (obj != null)
                                results.Add(obj);
                        }
                        catch (Exception ex)
                        {
                            context.Logger.LogLine($"Mapping error: {ex}");
                        }
                    }
                }

                lastKey = response.LastEvaluatedKey;

            } while (lastKey != null && lastKey.Count > 0);

            return await ConvertToModelAsync(
                results
                    .OrderByDescending(x => x.EarnedDate)
                    .ToList(), context
            );
        }

        public static async Task<ReferralEarningsSummary> BuildEarningsSummaryAsync(
            string referrerAccountID,
            List<ReferralCommission> commissions,
            ILambdaContext context)
        {
            commissions ??= new List<ReferralCommission>();

            decimal SumByStatus(string status)
            {
                return commissions
                    .Where(x => !FormatValue.EmptyValue(x.Status) &&
                                x.Status.Trim().Equals(status, StringComparison.OrdinalIgnoreCase))
                    .Sum(x => x.CommissionAmount);
            }

            int CountByStatus(string status)
            {
                return commissions.Count(x =>
                    !FormatValue.EmptyValue(x.Status) &&
                    x.Status.Trim().Equals(status, StringComparison.OrdinalIgnoreCase));
            }

            var currency = commissions
                .FirstOrDefault(x => !FormatValue.EmptyValue(x.Currency))
                ?.Currency ?? "USD";

            var pending = SumByStatus(ReferralCommissionStatus.Pending);
            var approved = SumByStatus(ReferralCommissionStatus.Approved);
            var payable = SumByStatus(ReferralCommissionStatus.Payable);
            var available = SumByStatus(ReferralCommissionStatus.Available);
            var paid = SumByStatus(ReferralCommissionStatus.Paid);
            var reversed = SumByStatus(ReferralCommissionStatus.Reversed);

            var nextPayable = commissions
                .Where(x => !FormatValue.EmptyValue(x.Status) &&
                            x.Status.Trim().Equals(ReferralCommissionStatus.Payable, StringComparison.OrdinalIgnoreCase))
                .OrderBy(x => x.AvailableDate)
                .ToList();

            bool requireOnboarding = FormatValue.EmptyValue(await GetAccountProcessorTokenAsync(referrerAccountID, context));

            return new ReferralEarningsSummary
            {
                TotalEarned = pending + approved + payable + paid,
                Pending = pending,
                Approved = approved,
                Payable = payable,
                PaidOut = paid,
                Reversed = reversed,
                Available = available,
                Currency = currency,
                CommissionCount = commissions.Count,
                PendingCount = CountByStatus(ReferralCommissionStatus.Pending),
                PayableCount = CountByStatus(ReferralCommissionStatus.Payable),
                PaidCount = CountByStatus(ReferralCommissionStatus.Paid),
                AvailableCount = CountByStatus(ReferralCommissionStatus.Available),
                NextPayoutAmount = payable,
                NextPayoutDate = nextPayable.FirstOrDefault()?.AvailableDate,
                RequireOnboarding = requireOnboarding
            };
        }

        public static async Task<bool> CanCreateCommissionAsync(
            ReferralCommissionDb commission, ILambdaContext context)
        {
            if (commission == null) throw new ArgumentNullException(nameof(commission));
            if (string.IsNullOrWhiteSpace(commission.ReferralCode))
            {
                var attribution = await DbCRUD<ReferralAttributionDb>.ReadAsync(commission.RefereeAccountID, context);
                commission.ReferralCode = attribution?.ReferralCode;
            }
            if (string.IsNullOrWhiteSpace(commission.ReferralCode))
                throw new InvalidOperationException("A referral code is required to verify commission ownership.");
            var code = await DbCRUD<ReferralCodeDb>.ReadAsync(commission.ReferralCode, context);
            ReferralCommissionIntegrity.Validate(commission, code?.AccountID);
            var policy = await ReferralPolicyResolver.ResolveAsync(
                commission.ReferrerAccountID, commission.ProgramID, context);
            // Existing policies only controlled release. Opt into accrual timeboxing
            // with a rolling basis and a nonzero duration.
            if (!ReferralPayoutEligibilityService.IsRollingWindow(policy) ||
                !(policy.RequireWithinPayoutWindow ?? true)) return true;
            var eligibility = await ReferralEligibilityDataProvider.BuildAsync(commission, policy, context);
            string reason = ReferralPayoutEligibilityService.EvaluateEarningWindow(policy, eligibility);
            if (reason == null) return true;
            Logger.Info($"Referral commission skipped: {reason} Referee={commission.RefereeAccountID}", context);
            return false;
        }

        public static async Task<ReferralCommissionDb> ApplyPayoutPolicyAsync(
            ReferralCommissionDb commission,
            ILambdaContext context)
        {
            if (commission == null)
                return null;

            ReferralPayoutPolicyDb policy =
                await ReferralPolicyResolver.ResolveAsync(
                    commission.ReferrerAccountID,
                    commission.ProgramID,
                    context);

            if (policy == null)
            {
                commission.EligibilityStatus = "pending";
                commission.EligibilityReason = "No payout policy found.";
                commission.UpdateDateEpochMs =
                    DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

                await SaveCommissionAsync(commission, context);
                return commission;
            }

            ReferralPayoutEligibilityContext eligibilityContext =
                await ReferralEligibilityDataProvider.BuildAsync(
                    commission,
                    policy,
                    context);

            if (eligibilityContext == null)
            {
                commission.EligibilityStatus = "pending";
                commission.EligibilityReason = "Unable to build payout eligibility context.";
                commission.PayoutPolicyID = policy.PolicyID;
                commission.PolicyCode = policy.PolicyCode;
                commission.UpdateDateEpochMs =
                    DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

                await SaveCommissionAsync(commission, context);
                return commission;
            }

            ReferralPayoutEligibilityResult result =
                ReferralPayoutEligibilityService.Evaluate(
                    policy,
                    eligibilityContext);

            commission.PayoutPolicyID = policy.PolicyID;
            commission.PolicyCode = policy.PolicyCode;

            commission.EligibilityStatus =
                result.IsEligible ? ReferralCommissionStatus.Eligible : ReferralCommissionStatus.Pending;

            commission.EligibilityReason =
                result.Reason;

            commission.UpdateDateEpochMs =
                DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            await SaveCommissionAsync(commission, context);

            return commission;
        }

        private static async Task SaveCommissionAsync(
            ReferralCommissionDb commission,
            ILambdaContext context)
        {
            if (commission == null)
                return;

            commission.UpdateDateEpochMs =
                DateTimeOffset.UtcNow
                    .ToUnixTimeMilliseconds();

            var db =
                Utility.Model
                    .PocoDynamoFactory
                    .GetClient(context);

            await db.PutItemAsync(commission);
        }
    


        public static SubscriptionCommissionCalculation ComputeSubscriptionCommission(
            decimal subscriptionFeePaid,
            string billingCycle,
            long currentReferrerPayoutCount,
            ProgramAttributes programAttributes)
        {
            if (subscriptionFeePaid <= 0 || programAttributes == null)
            {
                return new SubscriptionCommissionCalculation
                {
                    NewReferrerPayoutCount = currentReferrerPayoutCount
                };
            }

            int paidMonths = GetPaidMonthsFromBillingCycle(billingCycle);

            bool lifetimePayout = programAttributes.ReferrerPayoutFrequency == -1;

            long remainingEligibleMonths = lifetimePayout
                ? paidMonths
                : Math.Max(programAttributes.ReferrerPayoutFrequency - currentReferrerPayoutCount, 0);

            long commissionableMonths = Math.Min(paidMonths, remainingEligibleMonths);

            if (commissionableMonths <= 0)
            {
                return new SubscriptionCommissionCalculation
                {
                    NewReferrerPayoutCount = currentReferrerPayoutCount
                };
            }

            decimal monthlySubscriptionValue = Math.Round(
                subscriptionFeePaid / paidMonths,
                2,
                MidpointRounding.AwayFromZero);

            decimal commissionBaseAmount = Math.Round(
                monthlySubscriptionValue * commissionableMonths,
                2,
                MidpointRounding.AwayFromZero);

            decimal commissionAmount = 0;

            if (programAttributes.ReferrerPercentDiscount > 0)
            {
                commissionAmount += commissionBaseAmount *
                    ((decimal)programAttributes.ReferrerPercentDiscount / 100m);
            }

            if (programAttributes.ReferrerFixedAmountDiscount > 0)
            {
                commissionAmount += programAttributes.ReferrerFixedAmountDiscount * commissionableMonths;
            }

            commissionAmount = Math.Round(
                commissionAmount,
                2,
                MidpointRounding.AwayFromZero);

            return new SubscriptionCommissionCalculation
            {
                MonthlySubscriptionValue = monthlySubscriptionValue,
                CommissionableMonths = commissionableMonths,
                CommissionBaseAmount = commissionBaseAmount,
                CommissionAmount = commissionAmount,
                NewReferrerPayoutCount = currentReferrerPayoutCount + commissionableMonths
            };
        }

        private static int GetPaidMonthsFromBillingCycle(string billingCycle)
        {
            if (FormatValue.EmptyValue(billingCycle))
                return 1;

            if (RecurringFrequency.Equals(
                    billingCycle,
                    RecurringFrequency.FrequencyToString(RecurringFrequency.Frequency.Yearly)))
                return 12;

            if (billingCycle.Equals("annual", StringComparison.OrdinalIgnoreCase))
                return 12;

            if (billingCycle.Equals("yearly", StringComparison.OrdinalIgnoreCase))
                return 12;

            return 1;
        }

        public static async Task<decimal> GetAvailableToCollectAmountAsync(
            string referrerAccountID,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(referrerAccountID))
                return 0m;

            List<ReferralCommission> commissions =
                await GetByCommissionsAsync(
                    referrerAccountID,
                    ReferralCommissionStatus.Available,
                    context);

            decimal availableAmount = commissions
                .Where(x =>
                    x != null &&
                    !FormatValue.EmptyValue(x.Status) &&
                    x.Status.Equals(
                        ReferralCommissionStatus.Available,
                        StringComparison.OrdinalIgnoreCase))
                .Sum(x => x.CommissionAmount);

            return Math.Max(
                0m,
                Math.Round(
                    availableAmount,
                    2,
                    MidpointRounding.AwayFromZero));
        }

        public static async Task<decimal> GetAvailableCommissionForPayoutAsync(
            string referrerAccountID,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(referrerAccountID))
                return 0m;

            var commissions = await GetByCommissionsAsync(
                referrerAccountID,
                ReferralCommissionStatus.Available,
                context);

            decimal availableCommission = commissions
                .Where(x => x != null &&
                            !FormatValue.EmptyValue(x.Status) &&
                            x.Status.Equals(
                                ReferralCommissionStatus.Available,
                                StringComparison.OrdinalIgnoreCase))
                .Sum(x => x.CommissionAmount);

            return Math.Max(
                0m,
                Math.Round(availableCommission, 2));
        }

        public static async Task<int> PromotePendingCommissionsToAvailableAsync(
            string runway,
            ILambdaContext context)
        {
            const string operation = "PromotePendingCommissionsToAvailableAsync";

            const string PendingStatus = ReferralCommissionStatus.Pending;
            const string AvailableStatus = ReferralCommissionStatus.Available;

            DateTime utcNow = DateTime.UtcNow;
            string nowText = utcNow.ToString("o");

            var db = Utility.Model.PocoDynamoFactory.GetClient(context);

            var request = new QueryRequest
            {
                TableName = "ReferralCommission",
                IndexName = "Status-index",
                KeyConditionExpression = "#status = :pendingStatus",
                FilterExpression = "AvailableDate <= :now",
                ExpressionAttributeNames = new Dictionary<string, string>
                {
                    ["#status"] = "Status"
                },
                ExpressionAttributeValues = new Dictionary<string, AttributeValue>
                {
                    [":pendingStatus"] = new AttributeValue { S = PendingStatus },
                    [":now"] = new AttributeValue { S = nowText }
                }
            };

            if (FormatValue.NotEmptyValue(runway))
            {
                request.FilterExpression += " AND #runway = :runway";
                request.ExpressionAttributeNames["#runway"] = "Runway";
                request.ExpressionAttributeValues[":runway"] = new AttributeValue { S = runway };
            }

            var table = db.GetTableMetadata<ReferralCommissionDb>();

            int promotedCount = 0;
            int skippedCount = 0;

            Dictionary<string, AttributeValue> lastKey = null;

            do
            {
                request.ExclusiveStartKey = lastKey;

                var response = await db.DynamoDb.QueryAsync(request);

                if (response?.Items != null)
                {
                    foreach (var item in response.Items)
                    {
                        ReferralCommissionDb commission = null;

                        try
                        {
                            commission = db.Converters.FromAttributeValues<ReferralCommissionDb>(
                                table,
                                item);
                        }
                        catch (Exception ex)
                        {
                            skippedCount++;
                            context?.Logger?.LogLine($"{operation}: Commission mapping error: {ex}");
                            continue;
                        }

                        if (commission == null || FormatValue.EmptyValue(commission.CommissionID))
                        {
                            skippedCount++;
                            continue;
                        }

                        if (!string.Equals(
                                commission.Status,
                                PendingStatus,
                                StringComparison.OrdinalIgnoreCase))
                        {
                            skippedCount++;
                            continue;
                        }

                        if (!commission.AvailableDate.HasValue ||
                            commission.AvailableDate.Value > utcNow)
                        {
                            skippedCount++;

                            context?.Logger?.LogLine(
                                $"{operation}: Skipped. Hold period not completed. " +
                                $"CommissionID={commission.CommissionID}, " +
                                $"AvailableDate={commission.AvailableDate:o}, " +
                                $"UtcNow={utcNow:o}");

                            continue;
                        }

                        if (FormatValue.NotEmptyValue(runway) &&
                            !string.Equals(
                                commission.Runway,
                                runway,
                                StringComparison.OrdinalIgnoreCase))
                        {
                            skippedCount++;
                            continue;
                        }

                        commission = await ApplyPayoutPolicyAsync(
                            commission,
                            context);

                        if (commission == null)
                        {
                            skippedCount++;
                            continue;
                        }

                        if (!string.Equals(
                                commission.EligibilityStatus,
                                ReferralCommissionStatus.Eligible,
                                StringComparison.OrdinalIgnoreCase))
                        {
                            skippedCount++;

                            context?.Logger?.LogLine(
                                $"{operation}: Skipped. Referral policy not satisfied. " +
                                $"CommissionID={commission.CommissionID}, " +
                                $"EligibilityStatus={commission.EligibilityStatus}, " +
                                $"EligibilityReason={commission.EligibilityReason}");

                            continue;
                        }

                        await DbCRUD<ReferralCommissionDb>.UpdateAsync(
                            commission.CommissionID,
                            context,
                            put: () => new ReferralCommissionDb
                            {
                                Status = AvailableStatus,
                                EligibilityStatus = ReferralCommissionStatus.Eligible,
                                EligibilityReason = "Referral policy satisfied. Commission is available for collection.",
                                LastUpdate = DefaultValue.UtcNow(),
                                UpdateDateEpochMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
                            });

                        promotedCount++;

                        context?.Logger?.LogLine(
                            $"{operation}: Promoted commission to available. " +
                            $"CommissionID={commission.CommissionID}, " +
                            $"ReferrerAccountID={commission.ReferrerAccountID}, " +
                            $"Amount={commission.CommissionAmount}");
                    }
                }

                lastKey = response?.LastEvaluatedKey;

            } while (lastKey != null && lastKey.Count > 0);

            context?.Logger?.LogLine(
                $"{operation} completed. Runway={runway}, Promoted={promotedCount}, Skipped={skippedCount}");

            return promotedCount;
        }
        public static async Task<List<ReferralCommissionDb>> GetByRedemptionIDAsync(
            string redemptionID,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(redemptionID))
                return new List<ReferralCommissionDb>();

            var db = Utility.Model.PocoDynamoFactory.GetClient(context);

            var request = new QueryRequest
            {
                TableName = "ReferralCommission",
                IndexName = "RedemptionID-index",
                KeyConditionExpression = "RedemptionID = :redemptionID",
                ExpressionAttributeValues = new Dictionary<string, AttributeValue>
                {
                    [":redemptionID"] = new AttributeValue { S = redemptionID }
                }
            };

            var table = db.GetTableMetadata<ReferralCommissionDb>();
            var results = new List<ReferralCommissionDb>();

            Dictionary<string, AttributeValue> lastKey = null;

            do
            {
                request.ExclusiveStartKey = lastKey;

                var response = await db.DynamoDb.QueryAsync(request);

                if (response?.Items != null)
                {
                    foreach (var item in response.Items)
                    {
                        var row =
                            db.Converters.FromAttributeValues<ReferralCommissionDb>(
                                table,
                                item);

                        if (row != null)
                            results.Add(row);
                    }
                }

                lastKey = response?.LastEvaluatedKey;

            } while (lastKey != null && lastKey.Count > 0);

            return results;
        }

    public static async Task<ReferralCommissionReservationResult>
        MarkAvailableCommissionsAsPayableAsync(
            string referrerAccountID,
            string redemptionID,
            decimal requestedAmount,
            ILambdaContext context)
        {
            const string operation =
                "MarkAvailableCommissionsAsPayableAsync";

            if (FormatValue.EmptyValue(referrerAccountID))
            {
                throw ResponseStatusFactory.BadRequest(
                    "ReferrerAccountID is required.");
            }

            if (FormatValue.EmptyValue(redemptionID))
            {
                throw ResponseStatusFactory.BadRequest(
                    "RedemptionID is required.");
            }

            if (requestedAmount <= 0)
            {
                throw ResponseStatusFactory.BadRequest(
                    "Requested amount must be greater than zero.");
            }

            requestedAmount = Math.Round(
                requestedAmount,
                2,
                MidpointRounding.AwayFromZero);

            List<ReferralCommission> commissions =
                await GetByCommissionsAsync(
                    referrerAccountID,
                    ReferralCommissionStatus.Available,
                    context);

            List<ReferralCommission> available = commissions
                .Where(x =>
                    x != null &&
                    !FormatValue.EmptyValue(x.CommissionID) &&
                    !FormatValue.EmptyValue(x.Status) &&
                    x.Status.Equals(
                        ReferralCommissionStatus.Available,
                        StringComparison.OrdinalIgnoreCase))
                .OrderBy(x => x.AvailableDate)
                .ThenBy(x => x.EarnedDate)
                .ToList();

            decimal availableTotal = Math.Round(
                available.Sum(x => x.CommissionAmount),
                2,
                MidpointRounding.AwayFromZero);

            /*
             * Until partial allocation is implemented,
             * require collection of the full available balance.
             */
            if (requestedAmount != availableTotal)
            {
                throw ResponseStatusFactory.BadRequest(
                    $"Requested amount must equal the complete available " +
                    $"commission balance. " +
                    $"Requested={requestedAmount:C}, " +
                    $"Available={availableTotal:C}.");
            }

            DateTime utcNow = DefaultValue.UtcNow();

            long updateEpochMs =
                DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            var result =
                new ReferralCommissionReservationResult();

            foreach (ReferralCommission commission in available)
            {
                await DbCRUD<ReferralCommissionDb>.UpdateAsync(
                    commission.CommissionID,
                    context,
                    put: () => new ReferralCommissionDb
                    {
                        Status =
                            ReferralCommissionStatus.Payable,

                        RedemptionID =
                            redemptionID,

                        RedemptionDate =
                            utcNow,

                        LastUpdate =
                            utcNow,

                        UpdateDateEpochMs =
                            updateEpochMs
                    });

                result.Amount +=
                    commission.CommissionAmount;

                result.Count++;

                result.CommissionIDs.Add(
                    commission.CommissionID);
            }

            result.Amount = Math.Round(
                result.Amount,
                2,
                MidpointRounding.AwayFromZero);

            context?.Logger?.LogLine(
                $"{OperationName}::{operation}: " +
                $"Commissions reserved. " +
                $"RedemptionID={redemptionID}, " +
                $"ReferrerAccountID={referrerAccountID}, " +
                $"RequestedAmount={requestedAmount}, " +
                $"ReservedAmount={result.Amount}, " +
                $"ReservedCount={result.Count}");

            return result;
        }

        public static async Task<string> GetAccountProcessorTokenAsync(string accountID, ILambdaContext context)
        {
            string processorAccountToken = "";
            try
            {
                string runway = AWSBaseClass.GetAlias(context);
                if (FormatValue.NotEmptyValue(accountID))
                {
                    AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
                    if (FormatValue.NotNull(dbAccount))
                    {
                        Dictionary<string, string> dictAccountToken = ProcessorOperation.GetRunwayProcessorToken(dbAccount.ProcessorRunwayToken);

                        if (dictAccountToken.ContainsKey(runway))
                        {
                            processorAccountToken = dictAccountToken[runway];

                            if (FormatValue.EmptyValue(processorAccountToken))
                            {
                                if (RunwayType.StringToType(runway) == RunwayType.Type.Development)
                                {
                                    // use runway = dev token
                                    processorAccountToken = dictAccountToken[RunwayType.TypeToString(RunwayType.Type.Dev)];
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
            }

            return processorAccountToken;
        }
    }
}
