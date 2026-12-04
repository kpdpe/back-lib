using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.Account.Model;
using ScanPay.CRM.Model;
using ScanPay.DataModel.Model;
using ScanPay.Organization.Model;
using ScanPay.Payment.Model;
using ScanPay.QRCode.Model;
using ScanPay.Queue.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using ServiceStack;
using ServiceStack.Aws.DynamoDb;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Payment.Model
{
    public class PaymentScheduler : BaseLambdaClass
    {
        protected string _accountID = DefaultValue.EMPTY_STRING;
        protected string _email = DefaultValue.EMPTY_STRING;

        public PaymentScheduler(string accountID, string email, ILambdaContext context)
            : base(context)
        {
            _accountID = accountID;
            _email = email;
        }

        public PaymentScheduler(ILambdaContext context)
            : base(context)
        {
        }

        public static void ValidateSchedulePaymentSource(SchedulePayment schedule)
        {
            bool manualPledge = schedule.EmailLink == true &&
                SchedulePaymentType.StringToType(schedule.ScheduleType) == SchedulePaymentType.Type.Pledge;
            if (manualPledge) {
                schedule.PaymentSourceID = "";
                schedule.PaymentSourceType = "";
                schedule.PaymentSourceName = "";
                return;
            }
            if (FormatValue.EmptyValue(schedule.PaymentSourceID) || FormatValue.EmptyValue(schedule.PaymentSourceType))
                throw ResponseStatusFactory.BadRequest("A payment source is required for automatic payment.");
        }

        #region Helpers

        public static async Task<string> GetPaymentSourceNameAsync(
            string paymentMethod,
            string paymentSourceID,
            ILambdaContext context)
        {
            string paymentSourceName = DefaultValue.EMPTY_STRING;

            if (PaymentMethods.StringToMethod(paymentMethod) == PaymentMethods.Method.ChargeCard)
            {
                WalletPaymentSourceDb dbCard = await DbCRUD<WalletPaymentSourceDb>.ReadAsync(paymentSourceID, context);
                if (FormatValue.NotNull(dbCard))
                {
                    paymentSourceName = $"{dbCard.CardBrand} - {dbCard.Last4}";
                }
            }
            else if (PaymentMethods.StringToMethod(paymentMethod) == PaymentMethods.Method.Ach)
            {
                WalletPaymentSourceDb dbBank = await DbCRUD<WalletPaymentSourceDb>.ReadAsync(paymentSourceID, context);
                if (FormatValue.NotNull(dbBank))
                {
                    paymentSourceName = $"{dbBank.BankAccountType} - {dbBank.Last4}";
                }
            }

            return paymentSourceName.ToUpperInvariant();
        }

        public static string BuildDueDateString(DateTime dueDateUtc)
        {
            return dueDateUtc.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        public static string BuildLogicalChargeKey(string schedulePaymentId, DateTime dueDateUtc)
        {
            return $"{schedulePaymentId}:{BuildDueDateString(dueDateUtc)}";
        }

        public static string BuildIdempotencyKey(string schedulePaymentTransactionId, int attemptNumber)
        {
            return $"charge:{schedulePaymentTransactionId}:{attemptNumber}";
        }

        public static async Task MarkSucceededAsync(
            string schedulePaymentTransactionId,
            string transactionId,
            string settlementId,
            string statusReason,
            ILambdaContext context)
        {
            await DbCRUD<SchedulePaymentTransactionDb>.UpdateAsync(
                schedulePaymentTransactionId,
                context,
                put: () => new SchedulePaymentTransactionDb
                {
                    StatusState = TransactionStatus.StatusToString(TransactionStatus.Status.Succeeded),
                    StatusReason = statusReason ?? DefaultValue.EMPTY_STRING,
                    ProcessedDate = DateTime.UtcNow,
                    TransactionID = transactionId ?? DefaultValue.EMPTY_STRING,
                    xReference = settlementId ?? DefaultValue.EMPTY_STRING,
                    ProcessingExpireDate = null,
                    LastUpdate = DateTime.UtcNow
                });

            await EnsureNextSchedulePaymentTransactionAsync(
                schedulePaymentTransactionId,
                context);
        }

        public static async Task MarkFailedAsync(
            string schedulePaymentTransactionId,
            string reason,
            ILambdaContext context)
        {
            await DbCRUD<SchedulePaymentTransactionDb>.UpdateAsync(
                schedulePaymentTransactionId,
                context,
                put: () => new SchedulePaymentTransactionDb
                {
                    StatusState = TransactionStatus.StatusToString(TransactionStatus.Status.Fail),
                    StatusReason = reason ?? "Scheduled payment processing failed.",
                    FailureMessage = reason ?? "Scheduled payment processing failed.",
                    ProcessingLeaseID = DefaultValue.EMPTY_STRING,
                    ProcessingStartedDate = null,
                    ProcessingExpireDate = null,
                    LastUpdate = DateTime.UtcNow
                });
        }

        public static async Task MarkRequireActionAsync(
            string schedulePaymentTransactionId,
            string reason,
            ILambdaContext context)
        {
            await DbCRUD<SchedulePaymentTransactionDb>.UpdateAsync(
                schedulePaymentTransactionId,
                context,
                put: () => new SchedulePaymentTransactionDb
                {
                    StatusState = TransactionStatus.StatusToString(TransactionStatus.Status.RequireAction),
                    StatusReason = reason ?? "Payment requires action.",
                    RequireAction = RequireActionType.TypeToString(RequireActionType.Type.PaymentMethod),
                    RequireActionReason = reason ?? DefaultValue.EMPTY_STRING,
                    ProcessingLeaseID = DefaultValue.EMPTY_STRING,
                    ProcessingStartedDate = null,
                    ProcessingExpireDate = null,
                    LastUpdate = DateTime.UtcNow
                });
        }

        public static async Task<bool> ValidateExistingLeaseAsync(
            string schedulePaymentTransactionId,
            string leaseId,
            ILambdaContext context)
        {
            try
            {
                SchedulePaymentTransactionDb dbTx =
                    await DbCRUD<SchedulePaymentTransactionDb>.ReadAsync(schedulePaymentTransactionId, context);

                if (FormatValue.IsNull(dbTx))
                    return false;

                if (TransactionStatus.StringToStatus(dbTx.StatusState) != TransactionStatus.Status.Processing)
                    return false;

                if (!string.Equals(dbTx.ProcessingLeaseID, leaseId, StringComparison.Ordinal))
                    return false;

                if (dbTx.ProcessingExpireDate.HasValue &&
                    dbTx.ProcessingExpireDate.Value < DateTime.UtcNow)
                    return false;

                return true;
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SchedulePay::ValidateExistingLeaseAsync", ex, context);
                throw;
            }
        }

        public static async Task<bool> TryClaimForProcessingAtomicAsync(
            string schedulePaymentTransactionId,
            string leaseId,
            ILambdaContext context)
        {
            try
            {
                var request = ScheduledPaymentStateUpdates.Claim(
                    schedulePaymentTransactionId, leaseId, DateTime.UtcNow);

                await DbCRUD<SchedulePaymentTransactionDb>.UpdateAsync(request, context);
                return true;
            }
            catch (ConditionalCheckFailedException)
            {
                return false;
            }
        }

        public static async Task<bool> LogicalChargeKeyExistsAsync(
            string logicalChargeKey,
            ILambdaContext context)
        {
            try
            {
                var attrValues = new Dictionary<string, AttributeValue>
                {
                    [":v_LogicalChargeKey"] = new AttributeValue(logicalChargeKey)
                };

                QueryRequest request = new QueryRequest
                {
                    TableName = "SchedulePaymentTransaction",
                    IndexName = "LogicalChargeKey-index",
                    KeyConditionExpression = "LogicalChargeKey = :v_LogicalChargeKey",
                    ExpressionAttributeValues = attrValues
                };

                IAsyncEnumerable<SchedulePaymentTransactionDb> rows =
                    DbCRUD<SchedulePaymentTransactionDb>.QueryAsync(request, context);

                if (FormatValue.NotNull(rows))
                {
                    return (await rows.CountAsync()) > 0;
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentScheduler::LogicalChargeKeyExistsAsync", ex, context);
                throw;
            }

            return false;
        }

        public static async Task<bool> NextPaymentExistsAsync(
            string fromSchedulePaymentTransactionID,
            ILambdaContext context)
        {
            bool exists = false;
            try
            {
                if (FormatValue.NotEmptyValue(fromSchedulePaymentTransactionID))
                {
                    var attrValues = new Dictionary<string, AttributeValue>
                    {
                        [":v_FromSchedulePaymentTransactionID"] =
                            new AttributeValue(fromSchedulePaymentTransactionID)
                    };

                    QueryRequest request = new QueryRequest
                    {
                        TableName = "SchedulePaymentTransaction",
                        IndexName = "FromSchedulePaymentTransactionID-index",
                        KeyConditionExpression = "FromSchedulePaymentTransactionID = :v_FromSchedulePaymentTransactionID",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<SchedulePaymentTransactionDb> transactions =
                        DbCRUD<SchedulePaymentTransactionDb>.QueryAsync(request, context);

                    if (FormatValue.NotNull(transactions))
                    {
                        exists = (await transactions.CountAsync()) > 0;
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentScheduler::NextPaymentExistsAsync", ex, context);
                throw;
            }
            return exists;
        }

        #endregion

        #region Schedule Creation

        public static async Task<SchedulePaymentTransactionDb> GetByLogicalChargeKeyAsync(
            string logicalChargeKey,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(logicalChargeKey))
                return null;

            var attrValues = new Dictionary<string, AttributeValue>
            {
                [":v_LogicalChargeKey"] = new AttributeValue(logicalChargeKey)
            };

            QueryRequest request = new QueryRequest
            {
                TableName = "SchedulePaymentTransaction",
                IndexName = "LogicalChargeKey-index",
                KeyConditionExpression = "LogicalChargeKey = :v_LogicalChargeKey",
                ExpressionAttributeValues = attrValues
            };

            IAsyncEnumerable<SchedulePaymentTransactionDb> rows =
                DbCRUD<SchedulePaymentTransactionDb>.QueryAsync(request, context);

            if (FormatValue.IsNull(rows))
                return null;

            return await rows.FirstOrDefaultAsync();
        }

        public static async Task<SchedulePaymentTransactionDb> GetNextPaymentByParentAsync(
            string fromSchedulePaymentTransactionID,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(fromSchedulePaymentTransactionID))
                return null;

            var attrValues = new Dictionary<string, AttributeValue>
            {
                [":v_FromSchedulePaymentTransactionID"] =
                    new AttributeValue(fromSchedulePaymentTransactionID)
            };

            QueryRequest request = new QueryRequest
            {
                TableName = "SchedulePaymentTransaction",
                IndexName = "FromSchedulePaymentTransactionID-index",
                KeyConditionExpression = "FromSchedulePaymentTransactionID = :v_FromSchedulePaymentTransactionID",
                ExpressionAttributeValues = attrValues
            };

            IAsyncEnumerable<SchedulePaymentTransactionDb> rows =
                DbCRUD<SchedulePaymentTransactionDb>.QueryAsync(request, context);

            if (FormatValue.IsNull(rows))
                return null;

            return await rows.FirstOrDefaultAsync();
        }

        private static async Task UpdateScheduleNextDuePaymentIDAsync(
            string schedulePaymentID,
            string nextDuePaymentID,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(schedulePaymentID) ||
                FormatValue.EmptyValue(nextDuePaymentID))
            {
                return;
            }

            await DbCRUD<SchedulePaymentDb>.UpdateAsync(
                schedulePaymentID,
                context,
                put: () => new SchedulePaymentDb
                {
                    NextDuePaymentID = nextDuePaymentID,
                    LastUpdate = DefaultValue.UtcNow()
                });
        }

        public static async Task<string> CreatePaymentTransactionAsync(
            string fromSchedulePaymentTransactionID,
            DateTime? dueDate,
            SchedulePayment schedulePayment,
            ILambdaContext context)
        {
            if (FormatValue.DateUndefined(dueDate))
                return DefaultValue.EMPTY_STRING;

            if (FormatValue.IsNull(schedulePayment))
                return DefaultValue.EMPTY_STRING;

            if (FormatValue.EmptyValue(schedulePayment.SchedulePaymentID))
                return DefaultValue.EMPTY_STRING;

            string dueDateString =
                BuildDueDateString(dueDate.Value);

            string logicalChargeKey =
                BuildLogicalChargeKey(
                    schedulePayment.SchedulePaymentID,
                    dueDate.Value);

            string parentTransactionId =
                FormatValue.NotEmptyValue(fromSchedulePaymentTransactionID)
                    ? fromSchedulePaymentTransactionID
                    : schedulePayment.SchedulePaymentID;

            SchedulePaymentTransactionDb existingByLogicalChargeKey =
                await GetByLogicalChargeKeyAsync(
                    logicalChargeKey,
                    context);

            if (FormatValue.NotNull(existingByLogicalChargeKey))
            {
                Logger.LogLine(
                    $"CreatePaymentTransactionAsync: logical occurrence already exists: {logicalChargeKey}, id={existingByLogicalChargeKey.SchedulePaymentTransactionID}",
                    context);

                await UpdateScheduleNextDuePaymentIDAsync(
                    schedulePayment.SchedulePaymentID,
                    existingByLogicalChargeKey.SchedulePaymentTransactionID,
                    context);

                await PaymentOperation.RefreshSchedulePaymentCacheAsync(
                    schedulePayment.PayerAccountID,
                    "",
                    context,
                    false);

                return existingByLogicalChargeKey.SchedulePaymentTransactionID;
            }

            SchedulePaymentTransactionDb existingByParent =
                await GetNextPaymentByParentAsync(
                    parentTransactionId,
                    context);

            if (FormatValue.NotNull(existingByParent))
            {
                Logger.LogLine(
                    $"CreatePaymentTransactionAsync: next payment already exists for parent={parentTransactionId}, id={existingByParent.SchedulePaymentTransactionID}",
                    context);

                await UpdateScheduleNextDuePaymentIDAsync(
                    schedulePayment.SchedulePaymentID,
                    existingByParent.SchedulePaymentTransactionID,
                    context);

                await PaymentOperation.RefreshSchedulePaymentCacheAsync(
                    schedulePayment.PayerAccountID,
                    "",
                    context,
                    false);

                return existingByParent.SchedulePaymentTransactionID;
            }

            string paymentSourceName =
                FormatValue.NotEmptyValue(schedulePayment.PaymentSourceName)
                    ? schedulePayment.PaymentSourceName
                    : await GetPaymentSourceNameAsync(
                        schedulePayment.PaymentSourceType,
                        schedulePayment.PaymentSourceID,
                        context);

            string newSchedulePaymentTransactionID =
                FormatValue.DeterministicGuid(logicalChargeKey);

            SchedulePaymentTransactionDb dbItem =
                new SchedulePaymentTransactionDb
                {
                    SchedulePaymentTransactionID = newSchedulePaymentTransactionID,
                    SchedulePaymentID = schedulePayment.SchedulePaymentID,

                    PayeeAccountID = schedulePayment.PayeeAccountID,
                    PayerAccountID = schedulePayment.PayerAccountID,

                    Amount = schedulePayment.Amount,
                    TipAmount = schedulePayment.TipAmount,
                    PayerCoverAmount = schedulePayment.PayerCoverAmount,

                    CreateDate = DefaultValue.UtcNow(),
                    LastUpdate = DefaultValue.UtcNow(),

                    TargetSourceID = schedulePayment.TargetSourceID,
                    TargetSourceName = schedulePayment.TargetSourceName,
                    TargetSourceType = schedulePayment.TargetSourceType,

                    DueDate = dueDateString,
                    ScheduleDueDate = dueDate,

                    PaymentSourceType = schedulePayment.PaymentSourceType,
                    PaymentSourceID = schedulePayment.PaymentSourceID,
                    PaymentSourceName = paymentSourceName,

                    EmailLink = schedulePayment.EmailLink ?? false,

                    AppName = GetAliasApp(context),
                    Runway = GetAlias(context),

                    ScheduleType = schedulePayment.ScheduleType,
                    FromSchedulePaymentTransactionID = parentTransactionId,

                    LogicalChargeKey = logicalChargeKey,
                    StatusState = TransactionStatus.StatusToString(
                        TransactionStatus.Status.Scheduled)
                };

            try
            {
                await DbCRUD<SchedulePaymentTransactionDb>.CreateAsync(
                    dbItem,
                    context);
            }
            catch (ConditionalCheckFailedException)
            {
                Logger.LogLine(
                    $"CreatePaymentTransactionAsync: deterministic transaction already exists. logicalChargeKey={logicalChargeKey}, id={newSchedulePaymentTransactionID}",
                    context);
            }

            await UpdateScheduleNextDuePaymentIDAsync(
                schedulePayment.SchedulePaymentID,
                newSchedulePaymentTransactionID,
                context);

            await PaymentOperation.RefreshSchedulePaymentCacheAsync(
                schedulePayment.PayerAccountID,
                "",
                context,
                false);

            return newSchedulePaymentTransactionID;
        }

        protected static DateTime ComputeMonthlyDueDate(DateTime startDate, int numMonths = 1)
        {
            return startDate.AddMonths(numMonths);
        }

        protected static DateTime ComputeWeeklyDueDate(DateTime startDate, int numberOfWeeks = 1)
        {
            return startDate.AddDays(numberOfWeeks * 7);
        }

        protected static DateTime ComputeYearlyDueDate(DateTime startDate, int numberOfYears = 1)
        {
            return startDate.AddYears(numberOfYears);
        }

        protected static DateTime[] ComputeFirstPlusSixteethDueDates(DateTime today)
        {
            var firstThisMonth = new DateTime(today.Year, today.Month, 1);
            var sixteenthThisMonth = new DateTime(today.Year, today.Month, 16);

            if (today.Day < 16)
            {
                return new[]
                {
                    sixteenthThisMonth,
                    firstThisMonth.AddMonths(1)
                };
            }

            var firstNextMonth = firstThisMonth.AddMonths(1);
            var sixteenthNextMonth = firstNextMonth.AddDays(15);

            return new[]
            {
                firstNextMonth,
                sixteenthNextMonth
            };
        }

        public static DateTime? ComputeNextDueDate(SchedulePayment schedulePayment, DateTime fromDay)
        {
            DateTime? dueDate = null;

            bool validEndRange = false;
            if (FormatValue.IsNull(schedulePayment.EndDate))
            {
                validEndRange = true;
            }
            else
            {
                validEndRange = fromDay < schedulePayment.EndDate;
            }

            if (!validEndRange)
                return null;

            switch (RecurringFrequency.StringToFrequency(schedulePayment.Frequency))
            {
                case RecurringFrequency.Frequency.Monthly:
                    dueDate = ComputeMonthlyDueDate(fromDay);
                    break;

                case RecurringFrequency.Frequency.Weekly:
                    dueDate = ComputeWeeklyDueDate(fromDay);
                    break;

                case RecurringFrequency.Frequency.BiWeekly:
                    dueDate = ComputeWeeklyDueDate(fromDay, 2);
                    break;

                case RecurringFrequency.Frequency.Yearly:
                    dueDate = ComputeYearlyDueDate(fromDay);
                    break;

                case RecurringFrequency.Frequency.FirstPlusSixteen:
                    DateTime[] dueDates = ComputeFirstPlusSixteethDueDates(fromDay);
                    dueDate = dueDates.Length > 0 ? dueDates[0] : null;
                    break;
            }

            return dueDate;
        }

        public static DateTime? ComputeNextDueDate(string frequency, DateTime fromDay)
        {
            DateTime? dueDate = null;

            switch (RecurringFrequency.StringToFrequency(frequency))
            {
                case RecurringFrequency.Frequency.Monthly:
                    dueDate = ComputeMonthlyDueDate(fromDay);
                    break;

                case RecurringFrequency.Frequency.Weekly:
                    dueDate = ComputeWeeklyDueDate(fromDay);
                    break;

                case RecurringFrequency.Frequency.BiWeekly:
                    dueDate = ComputeWeeklyDueDate(fromDay, 2);
                    break;

                case RecurringFrequency.Frequency.Yearly:
                    dueDate = ComputeYearlyDueDate(fromDay);
                    break;

                case RecurringFrequency.Frequency.FirstPlusSixteen:
                    DateTime[] dueDates = ComputeFirstPlusSixteethDueDates(fromDay);
                    dueDate = dueDates.Length > 0 ? dueDates[0] : null;
                    break;
            }

            return dueDate;
        }

        protected static DateTime? ComputeInitialDueDate(SchedulePayment schedulePayment, DateTime fromDay)
        {
            DateTime? dueDate = null;

            if (FormatValue.NotNull(schedulePayment.EndDate) && fromDay >= schedulePayment.EndDate)
                return null;

            DateTime startDate = schedulePayment.StartDate ?? DefaultValue.UtcNow();

            switch (RecurringFrequency.StringToFrequency(schedulePayment.Frequency))
            {
                case RecurringFrequency.Frequency.Monthly:
                    dueDate = FormatValue.SameDate(startDate, fromDay) ? fromDay : ComputeMonthlyDueDate(startDate, 0);
                    break;

                case RecurringFrequency.Frequency.Weekly:
                    dueDate = FormatValue.SameDate(startDate, fromDay) ? fromDay : ComputeWeeklyDueDate(startDate, 0);
                    break;

                case RecurringFrequency.Frequency.BiWeekly:
                    dueDate = FormatValue.SameDate(startDate, fromDay) ? fromDay : ComputeWeeklyDueDate(startDate, 0);
                    break;

                case RecurringFrequency.Frequency.Yearly:
                    dueDate = FormatValue.SameDate(startDate, fromDay) ? fromDay : ComputeYearlyDueDate(startDate, 0);
                    break;

                case RecurringFrequency.Frequency.FirstPlusSixteen:
                    DateTime[] dueDates = ComputeFirstPlusSixteethDueDates(fromDay);
                    dueDate = dueDates.Length > 0 ? dueDates[0] : null;
                    break;

                case RecurringFrequency.Frequency.Onetime:
                    if (FormatValue.IsNull(schedulePayment.EndDate))
                    {
                        throw ResponseStatusFactory.BadRequest("End date is required for onetime schedule payment!");
                    }
                    dueDate = schedulePayment.EndDate;
                    break;

                default:
                    throw ResponseStatusFactory.BadRequest($"Unsupported frequency({schedulePayment.Frequency}) encountered!");
            }

            return dueDate;
        }


        #endregion

        #region Queue Preparation

        private static async Task HydrateTransactionIfNeededAsync(
            SchedulePaymentTransactionDb dbItem,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(dbItem.PayeeAccountID) || FormatValue.EmptyValue(dbItem.TargetSourceType))
            {
                Tuple<string, string, string, string> tplQrCodeInfo =
                    await QRCodeOperation.GetQRInfoAsync(dbItem.TargetSourceID, context);

                if (FormatValue.NotNull(tplQrCodeInfo))
                {
                    if (FormatValue.EmptyValue(dbItem.PayeeAccountID))
                    {
                        dbItem.PayeeAccountID = tplQrCodeInfo.Item3;
                    }

                    if (FormatValue.EmptyValue(dbItem.TargetSourceType))
                    {
                        dbItem.TargetSourceType = tplQrCodeInfo.Item4;
                    }

                    await DbCRUD<SchedulePaymentTransactionDb>.UpdateAsync(dbItem.SchedulePaymentTransactionID, context, put: () =>
                        new SchedulePaymentTransactionDb
                        {
                            PayeeAccountID = dbItem.PayeeAccountID,
                            TargetSourceType = dbItem.TargetSourceType,
                            LastUpdate = DefaultValue.UtcNow()
                        });
                }
            }
        }

        public static async Task<List<ProcessSchedulePayRequest>> PrepareDailyScheduleGivingAsync(
            string dueDate,
            ILambdaContext context)
        {
            var schedulePayList = new List<ProcessSchedulePayRequest>();

            try
            {
                if (FormatValue.EmptyValue(dueDate))
                    return schedulePayList;

                var attrValues = new Dictionary<string, AttributeValue>
                {
                    [":v_DueDate"] = new AttributeValue(dueDate)
                };

                QueryRequest request = new QueryRequest()
                {
                    TableName = "SchedulePaymentTransaction",
                    IndexName = "DueDate-index",
                    KeyConditionExpression = "DueDate = :v_DueDate",
                    ExpressionAttributeValues = attrValues
                };

                IAsyncEnumerable<SchedulePaymentTransactionDb> transactions =
                    DbCRUD<SchedulePaymentTransactionDb>.QueryAsync(request, context);

                if (FormatValue.IsNull(transactions))
                    return schedulePayList;

                string appName = GetAliasApp(context);
                string runway = GetAlias(context);
                List<SchedulePaymentTransactionDb> dbItems = await transactions.ToListAsync();

                foreach (SchedulePaymentTransactionDb dbItem in dbItems)
                {
                    bool sameEnv =
                        FormatValue.IsEqual(appName, dbItem.AppName) &&
                        FormatValue.IsEqual(runway, dbItem.Runway);

                    if (!sameEnv)
                        continue;

                    if (TransactionStatus.StringToStatus(dbItem.StatusState) != TransactionStatus.Status.Scheduled)
                        continue;

                    await HydrateTransactionIfNeededAsync(dbItem, context);

                    string leaseId = Guid.NewGuid().ToString("N");
                    bool claimed = await TryClaimForProcessingAtomicAsync(
                        dbItem.SchedulePaymentTransactionID,
                        leaseId,
                        context);

                    if (!claimed)
                        continue;

                    var data = new ProcessSchedulePayRequest()
                    {
                        SchedulePaymentTransactionID = dbItem.SchedulePaymentTransactionID,
                        ProcessingLeaseID = leaseId
                    };

                    QueuePayload payload = new QueuePayload()
                    {
                        QueueName = QueueName.NameToString(QueueName.Name.ProcessPayment),
                        AppName = AWSBaseClass.GetAliasApp(context),
                        Runway = AWSBaseClass.GetAlias(context),
                        Data = JsonConvert.SerializeObject(data),
                        Type = PayloadType.TypeToString(PayloadType.Type.SchedulePay)
                    };

                    await QueueHandling.PutOnQueueAsync(QueueName.Name.ProcessPayment, payload, context);
                    schedulePayList.Add(data);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentScheduler::PrepareDailyScheduleGivingAsync", ex, context);
                throw;
            }
            return schedulePayList;
        }

        public static async Task<List<ProcessSchedulePayRequest>> PrepareScheduleGivingAsync(
            DateTime dtDueDate,
            ILambdaContext context)
        {
            var schedulePayList = new List<ProcessSchedulePayRequest>();

            try
            {
                List<SchedulePaymentTransaction> schedulePaymentTransactions =
                    await PaymentOperation.GetSchedulePaymentTransactionsByStatusAsync(
                        StatusStateType.StatusToString(StatusStateType.Type.Scheduled),
                        context);

                if (FormatValue.IsNull(schedulePaymentTransactions))
                    return schedulePayList;

                string runway = GetAlias(context);

                List<SchedulePaymentTransaction> dueForProcessing =
                    schedulePaymentTransactions
                        .Where(item => item.ScheduleDueDate?.Date <= dtDueDate.Date &&
                                       FormatValue.IsEqual(item.Runway, runway) &&
                                       FormatValue.IsEqual(item.AppName, GetAliasApp(context)))
                        .ToList();

                foreach (SchedulePaymentTransaction item in dueForProcessing)
                {
                    SchedulePaymentTransactionDb dbItem =
                        await DbCRUD<SchedulePaymentTransactionDb>.ReadAsync(item.SchedulePaymentTransactionID, context);

                    if (FormatValue.IsNull(dbItem))
                        continue;

                    await HydrateTransactionIfNeededAsync(dbItem, context);

                    string leaseId = Guid.NewGuid().ToString("N");
                    bool claimed = await TryClaimForProcessingAtomicAsync(
                        dbItem.SchedulePaymentTransactionID,
                        leaseId,
                        context);

                    if (!claimed)
                        continue;

                    var data = new ProcessSchedulePayRequest()
                    {
                        SchedulePaymentTransactionID = dbItem.SchedulePaymentTransactionID,
                        ProcessingLeaseID = leaseId
                    };

                    Logger.Info($"ProcessSchedulePayRequest - {JsonConvert.SerializeObject(data)}", context)   ;
                    
                    QueuePayload payload = new QueuePayload()
                    {
                        QueueName = QueueName.NameToString(QueueName.Name.ProcessPayment),
                        AppName = AWSBaseClass.GetAliasApp(context),
                        Runway = AWSBaseClass.GetAlias(context),
                        Data = JsonConvert.SerializeObject(data),
                        Type = PayloadType.TypeToString(PayloadType.Type.SchedulePay)
                    };

                    await QueueHandling.PutOnQueueAsync(QueueName.Name.ProcessPayment, payload, context);
                    schedulePayList.Add(data);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentScheduler::PrepareScheduleGivingAsync", ex, context);
                throw;
            }
            return schedulePayList;
        }

        #endregion

        #region Existing CRUD / Update Methods (unchanged pattern)

        public async Task<string> GetSchedulePaymentTransactionID(string accountID, string schedulePaymentID)
        {
            string schedulePaymentTransactionID = DefaultValue.EMPTY_STRING;

            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    var attrValues = new Dictionary<string, AttributeValue>
                    {
                        [":v_PayerAccountID"] = new AttributeValue(accountID)
                    };

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "SchedulePaymentTransaction",
                        IndexName = "PayerAccountID-index",
                        KeyConditionExpression = "PayerAccountID = :v_PayerAccountID",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<SchedulePaymentTransactionDb> transactions =
                        DbCRUD<SchedulePaymentTransactionDb>.QueryAsync(request, _context);

                    if (FormatValue.NotNull(transactions))
                    {
                        List<SchedulePaymentTransactionDb> dbItems = await transactions.ToListAsync();
                        foreach (SchedulePaymentTransactionDb dbItem in dbItems)
                        {
                            if (FormatValue.IsEqual(schedulePaymentID, dbItem.SchedulePaymentID) &&
                                StatusStateType.StringToStatus(dbItem.StatusState) == StatusStateType.Type.Scheduled)
                            {
                                schedulePaymentTransactionID = dbItem.SchedulePaymentTransactionID;
                                break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentScheduler::GetSchedulePaymentTransactionID", ex, _context);
                throw;
            }

            return schedulePaymentTransactionID;
        }

        public async Task DeleteSchedulePaymentTransactionAsync(string accountID, string email, string schedulePaymentID)
        {
            try
            {
                string useAccountID = FormatValue.NotEmptyValue(accountID) ? accountID : email;
                if (FormatValue.NotEmptyValue(useAccountID))
                {
                    string schedulePaymentTransactionID = await GetSchedulePaymentTransactionID(useAccountID, schedulePaymentID);
                    if (FormatValue.NotEmptyValue(schedulePaymentTransactionID))
                    {
                        await DbCRUD<SchedulePaymentTransactionDb>.DeleteAsync(schedulePaymentTransactionID, _context);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentScheduler::DeleteSchedulePaymentTransactionAsync", ex, _context);
                throw;
            }
        }

        public async Task CancelSchedulePaymentTransactionAsync(string schedulePaymentTransactionID, string schedulePaymentType)
        {
            try
            {
                if (FormatValue.NotEmptyValue(schedulePaymentTransactionID))
                {
                    await DbCRUD<SchedulePaymentTransactionDb>.UpdateAsync(schedulePaymentTransactionID, _context, put: () =>
                        new SchedulePaymentTransactionDb
                        {
                            StatusState = StatusStateType.StatusToString(StatusStateType.Type.Canceled),
                            LastUpdate = DefaultValue.UtcNow()
                        });
                }          
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentScheduler::CancelSchedulePaymentTransactionAsync", ex, _context);
                throw;
            }
        }

        #endregion

        public async Task CreateSchedulePaymentTransactionAsync(SchedulePayment schedulePayment)
        {
            DateTime? dueDate = ComputeInitialDueDate(schedulePayment, DateTime.UtcNow);

            if (FormatValue.DateDefined(dueDate))
            {
                string newSchedulePaymentTransactionID =
                    await CreatePaymentTransactionAsync(
                        schedulePayment.NextDuePaymentID,
                        dueDate.Value,
                        schedulePayment,
                        _context);

                if (FormatValue.NotEmptyValue(newSchedulePaymentTransactionID))
                {
                    await DbCRUD<SchedulePaymentDb>.UpdateAsync(
                        schedulePayment.SchedulePaymentID,
                        _context,
                        put: () => new SchedulePaymentDb
                        {
                            StatusState = StatusStateType.StatusToString(StatusStateType.Type.Scheduled),
                            NextDuePaymentID = newSchedulePaymentTransactionID,
                            LastUpdate = DefaultValue.UtcNow(),
                        });

                    // we allow external user to create schedule payment with either accountID or email,
                    // but for caching we want to make sure we have the accountID. In case email is used,
                    // we will attempt to refresh cache with email as well, just in case.
                    bool isEmail = FormatValue.IsEmail(schedulePayment.PayerAccountID);

                    await PaymentOperation.RefreshSchedulePaymentCacheAsync(
                        isEmail ? "" : schedulePayment.PayerAccountID,
                        isEmail ? schedulePayment.PayerAccountID : "",
                        _context,
                        false);
                }
            }
        }

        public async Task<string> CreateSchedulePaymentAsync(SchedulePayment schedulePayment)
        {
            try
            {
                if (FormatValue.IsNull(schedulePayment))
                    throw ResponseStatusFactory.BadRequest("SchedulePayment is required.");

                if (FormatValue.EmptyValue(schedulePayment.PayerAccountID))
                    throw ResponseStatusFactory.BadRequest("PayerAccountID is required.");

                if (FormatValue.EmptyValue(schedulePayment.PayeeAccountID))
                    throw ResponseStatusFactory.BadRequest("PayeeAccountID is required.");

                if (FormatValue.EmptyValue(schedulePayment.TargetSourceID))
                    throw ResponseStatusFactory.BadRequest("TargetSourceID is required.");

                if (FormatValue.EmptyValue(schedulePayment.TargetSourceType))
                    throw ResponseStatusFactory.BadRequest("TargetSourceType is required.");

                if (FormatValue.EmptyValue(schedulePayment.ScheduleType))
                    throw ResponseStatusFactory.BadRequest("ScheduleType is required.");

                ValidateSchedulePaymentSource(schedulePayment);

                if (schedulePayment.Amount < 0)
                    throw ResponseStatusFactory.BadRequest("Amount cannot be negative.");

                if (FormatValue.IsNull(schedulePayment.StartDate))
                {
                    throw ResponseStatusFactory.BadRequest("Start date is required.");
                }

                if (FormatValue.NotNull(schedulePayment.EndDate) &&
                    FormatValue.NotNull(schedulePayment.StartDate) &&
                    schedulePayment.EndDate?.Date < schedulePayment.StartDate?.Date)
                {
                    throw ResponseStatusFactory.BadRequest("EndDate cannot be earlier than StartDate.");
                }
                SchedulePaymentType.TypeToString(SchedulePaymentType.Type.Donation);
                string campaignName = "";
                if ((SchedulePaymentType.StringToType(schedulePayment.ScheduleType) == SchedulePaymentType.Type.Donation) ||
                   (SchedulePaymentType.StringToType(schedulePayment.ScheduleType) == SchedulePaymentType.Type.Pledge))
                {
                    campaignName = await CampaignOperation.GetCampaignNameAsync(schedulePayment.TargetSourceID, _context);
                }

                string schedulePaymentID = FormatValue.NotEmptyValue(schedulePayment.SchedulePaymentID)
                    ? schedulePayment.SchedulePaymentID
                    : FormatValue.NewID();

                string paymentSourceName = await GetPaymentSourceNameAsync(
                    schedulePayment.PaymentSourceType,
                    schedulePayment.PaymentSourceID,
                    _context);

                string payeeAccountName = schedulePayment.PayeeAccountName;
                if (FormatValue.EmptyValue(payeeAccountName))
                {
                    payeeAccountName = await OrganizationOperation.GetOrganizationDisplayNameAsync(
                        schedulePayment.PayeeAccountID,
                        _context);
                }

                // Validate against authoritative QR ownership/type before persisting attribution.
                var smsMessageID = "";
                if (!string.IsNullOrWhiteSpace(schedulePayment.SmsMessageID))
                {
                    SmsAttribution.ExclusiveSocial(schedulePayment.SocialPostID, schedulePayment.SmsMessageID);
                    var resourceID = schedulePayment.TargetSourceID;
                    var resourceType = "campaign";
                    if (SchedulePaymentType.StringToType(schedulePayment.ScheduleType) == SchedulePaymentType.Type.Pledge)
                    {
                        var pledge = await DbCRUD<DonorPledgeDb>.ReadAsync(resourceID, _context);
                        if (pledge == null || pledge.OrganizationID != schedulePayment.PayeeAccountID ||
                            pledge.SmsMessageID != schedulePayment.SmsMessageID)
                            throw ResponseStatusFactory.BadRequest("SMS attribution does not match the saved pledge.");
                        resourceID = pledge.CampaignID;
                    }
                    else
                    {
                        var resource = await QRCodeOperation.GetQRInfoAsync(resourceID, _context);
                        if (resource == null || resource.Item3 != schedulePayment.PayeeAccountID)
                            throw ResponseStatusFactory.BadRequest("SMS giving resource does not belong to this organization.");
                        var type = QRCodeTypes.StringToType(resource.Item4, _context);
                        if (type != QRCodeTypes.Type.Offering && type != QRCodeTypes.Type.Campaign &&
                            type != QRCodeTypes.Type.Donate && type != QRCodeTypes.Type.Political)
                            throw ResponseStatusFactory.BadRequest("SMS attribution is unsupported for this giving resource.");
                        resourceType = type == QRCodeTypes.Type.Offering ? "offering" : "campaign";
                    }
                    smsMessageID = await SmsAttribution.ValidateResourceAsync(schedulePayment.SmsMessageID,
                        schedulePayment.PayeeAccountID, resourceID, resourceType, _context);
                }
                SchedulePaymentDb dbItem = new SchedulePaymentDb()
                {
                    SmsMessageID = smsMessageID,
                    SchedulePaymentID = schedulePaymentID,
                    PayeeAccountID = schedulePayment.PayeeAccountID,
                    PayeeAccountName = payeeAccountName,
                    PayerAccountID = schedulePayment.PayerAccountID,
                    Description = schedulePayment.Description,
                    CreateDate = DefaultValue.UtcNow(),
                    LastUpdate = DefaultValue.UtcNow(),
                    Amount = schedulePayment.Amount,
                    TipAmount = schedulePayment.TipAmount,
                    TipPercent = schedulePayment.TipPercent,
                    PayerCoverAmount = schedulePayment.PayerCoverAmount,
                    Frequency = schedulePayment.Frequency,
                    StartDate = schedulePayment.StartDate,
                    EndDate = schedulePayment.EndDate,
                    PaymentSourceID = schedulePayment.PaymentSourceID,
                    PaymentSourceType = schedulePayment.PaymentSourceType,
                    PaymentSourceName = paymentSourceName,
                    TargetSourceID = schedulePayment.TargetSourceID,
                    TargetSourceName = FormatValue.NotEmptyValue(schedulePayment.TargetSourceName) ? schedulePayment.TargetSourceName : campaignName,
                    TargetSourceType = schedulePayment.TargetSourceType,
                    ScheduleType = schedulePayment.ScheduleType,
                    EmailLink = schedulePayment.EmailLink ?? false,
                    PayerCoverFees = schedulePayment.PayerCoverFees,
                    Processor = schedulePayment.Processor,
                    StatusState = StatusStateType.StatusToString(StatusStateType.Type.Scheduled),
                    AppName = GetAliasApp(_context),
                    Runway = GetAlias(_context)
                };

                await DbCRUD<SchedulePaymentDb>.CreateAsync(dbItem, _context);

                schedulePayment.SchedulePaymentID = schedulePaymentID;
                schedulePayment.PaymentSourceName = paymentSourceName;
                schedulePayment.PayeeAccountName = payeeAccountName;

                await CreateSchedulePaymentTransactionAsync(schedulePayment);

                await PaymentOperation.RefreshSchedulePaymentCacheAsync(
                    schedulePayment.PayerAccountID,
                    _email,
                    _context,
                    false);

                return schedulePaymentID;
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentScheduler::CreateSchedulePaymentAsync", ex, _context);
                throw;
            }
        }

        public async Task CancelSchedulePaymentAsync(string schedulePaymentID, string schedulePaymentType)
        {
            try
            {
                if (FormatValue.EmptyValue(schedulePaymentID))
                    return;

                SchedulePaymentDb dbSchedulePayment =
                    await DbCRUD<SchedulePaymentDb>.ReadAsync(schedulePaymentID, _context);

                if (FormatValue.IsNull(dbSchedulePayment))
                    return;

                await DbCRUD<SchedulePaymentDb>.UpdateAsync(schedulePaymentID, _context, put: () =>
                    new SchedulePaymentDb
                    {
                        StatusState = StatusStateType.StatusToString(StatusStateType.Type.Canceled),
                        LastUpdate = DefaultValue.UtcNow()
                    });

                await CancelSchedulePaymentTransactionAsync(dbSchedulePayment.NextDuePaymentID, schedulePaymentType);

                await PaymentOperation.RefreshSchedulePaymentCacheAsync(
                    dbSchedulePayment.PayerAccountID,
                    _email,
                    _context,
                    false);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentScheduler::CancelSchedulePaymentAsync", ex, _context);
                throw;
            }
        }

        public async Task UpdateSchedulePaymentTransactionAsync(
            string schedulePaymentID,
            SchedulePaymentTransaction paymentTransaction)
        {
            try
            {
                if (FormatValue.EmptyValue(schedulePaymentID))
                    return;

                if (FormatValue.IsNull(paymentTransaction))
                    return;

                string schedulePaymentTransactionID =
                    await GetSchedulePaymentTransactionID(_accountID, schedulePaymentID);

                if (FormatValue.EmptyValue(schedulePaymentTransactionID))
                    return;

                SchedulePaymentTransactionDb dbItem =
                    await DbCRUD<SchedulePaymentTransactionDb>.ReadAsync(schedulePaymentTransactionID, _context);

                if (FormatValue.IsNull(dbItem))
                    return;

                string newDueDate = dbItem.DueDate;
                DateTime? newScheduleDueDate = dbItem.ScheduleDueDate;

                if (FormatValue.NotEmptyValue(paymentTransaction.DueDate))
                {
                    if (DateTime.TryParseExact(
                        paymentTransaction.DueDate,
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime parsedDueDate))
                    {
                        if (parsedDueDate.Date < DefaultValue.UtcNow().Date)
                            throw ResponseStatusFactory.BadRequest("Cannot set due date earlier than today.");

                        newDueDate = parsedDueDate.ToString("yyyy-MM-dd");
                        newScheduleDueDate = parsedDueDate;
                    }
                    else
                    {
                        throw ResponseStatusFactory.BadRequest("DueDate must be in yyyy-MM-dd format.");
                    }
                }

                await DbCRUD<SchedulePaymentTransactionDb>.UpdateAsync(schedulePaymentTransactionID, _context, put: () =>
                    new SchedulePaymentTransactionDb
                    {
                        DueDate = newDueDate,
                        ScheduleDueDate = newScheduleDueDate,
                        EmailLink = paymentTransaction.EmailLink ?? dbItem.EmailLink,
                        PaymentSourceID = FormatValue.NotEmptyValue(paymentTransaction.PaymentSourceID)
                            ? paymentTransaction.PaymentSourceID
                            : dbItem.PaymentSourceID,
                        PaymentSourceType = FormatValue.NotEmptyValue(paymentTransaction.PaymentSourceType)
                            ? paymentTransaction.PaymentSourceType
                            : dbItem.PaymentSourceType,
                        PaymentSourceName = FormatValue.NotEmptyValue(paymentTransaction.PaymentSourceName)
                            ? paymentTransaction.PaymentSourceName
                            : dbItem.PaymentSourceName,
                        Amount = paymentTransaction.Amount != 0
                            ? paymentTransaction.Amount
                            : dbItem.Amount,
                        TipAmount = paymentTransaction.TipAmount != 0
                            ? paymentTransaction.TipAmount
                            : dbItem.TipAmount,
                        LastUpdate = DefaultValue.UtcNow()
                    });

                await PaymentOperation.RefreshSchedulePaymentCacheAsync(
                    _accountID,
                    _email,
                    _context,
                    false);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentScheduler::UpdateSchedulePaymentTransactionAsync", ex, _context);
                throw;
            }
        }

        public async Task UpdateMySchedulePaymentAsync(
    string schedulePaymentType,
    string schedulePaymentID,
    SchedulePayment schedulePayment)
        {
            try
            {
                if (FormatValue.EmptyValue(schedulePaymentID))
                    throw ResponseStatusFactory.BadRequest("SchedulePaymentID is required.");

                SchedulePaymentDb dbItem =
                    await DbCRUD<SchedulePaymentDb>.ReadAsync(schedulePaymentID, _context);

                if (FormatValue.IsNull(dbItem))
                    throw ResponseStatusFactory.NotFound($"SchedulePayment {schedulePaymentID} not found.");

                // Resolve payment source name if changed
                string paymentSourceName = dbItem.PaymentSourceName;

                if (FormatValue.NotEmptyValue(schedulePayment.PaymentSourceID) &&
                    schedulePayment.PaymentSourceID != dbItem.PaymentSourceID)
                {
                    paymentSourceName = await GetPaymentSourceNameAsync(
                        schedulePayment.PaymentSourceType,
                        schedulePayment.PaymentSourceID,
                        _context);
                }

                await DbCRUD<SchedulePaymentDb>.UpdateAsync(schedulePaymentID, _context, put: () =>
                    new SchedulePaymentDb
                    {
                        Description = FormatValue.NotEmptyValue(schedulePayment.Description)
                            ? schedulePayment.Description
                            : dbItem.Description,

                        Amount = schedulePayment.Amount != 0
                            ? schedulePayment.Amount
                            : dbItem.Amount,

                        TipAmount = schedulePayment.TipAmount != 0
                            ? schedulePayment.TipAmount
                            : dbItem.TipAmount,

                        TipPercent = schedulePayment.TipPercent != 0
                            ? schedulePayment.TipPercent
                            : dbItem.TipPercent,

                        PayerCoverAmount = schedulePayment.PayerCoverAmount != 0
                            ? schedulePayment.PayerCoverAmount
                            : dbItem.PayerCoverAmount,

                        Frequency = FormatValue.NotEmptyValue(schedulePayment.Frequency)
                            ? schedulePayment.Frequency
                            : dbItem.Frequency,

                        StartDate = FormatValue.NotNull(schedulePayment.StartDate)
                            ? schedulePayment.StartDate
                            : dbItem.StartDate,

                        EndDate = FormatValue.NotNull(schedulePayment.EndDate)
                            ? schedulePayment.EndDate
                            : dbItem.EndDate,

                        PaymentSourceID = FormatValue.NotEmptyValue(schedulePayment.PaymentSourceID)
                            ? schedulePayment.PaymentSourceID
                            : dbItem.PaymentSourceID,

                        PaymentSourceType = FormatValue.NotEmptyValue(schedulePayment.PaymentSourceType)
                            ? schedulePayment.PaymentSourceType
                            : dbItem.PaymentSourceType,

                        PaymentSourceName = paymentSourceName,

                        EmailLink = schedulePayment.EmailLink ?? dbItem.EmailLink,

                        PayerCoverFees = schedulePayment.PayerCoverFees
                            ? schedulePayment.PayerCoverFees
                            : dbItem.PayerCoverFees,

                        Processor = FormatValue.NotEmptyValue(schedulePayment.Processor)
                            ? schedulePayment.Processor
                            : dbItem.Processor,

                        LastUpdate = DefaultValue.UtcNow()
                    });

                // Update next scheduled transaction if one exists
                if (FormatValue.NotEmptyValue(dbItem.NextDuePaymentID))
                {
                    SchedulePaymentTransactionDb dbTransaction =
                        await DbCRUD<SchedulePaymentTransactionDb>.ReadAsync(
                            dbItem.NextDuePaymentID,
                            _context);

                    if (FormatValue.NotNull(dbTransaction))
                    {
                        await DbCRUD<SchedulePaymentTransactionDb>.UpdateAsync(
                            dbItem.NextDuePaymentID,
                            _context,
                            put: () => new SchedulePaymentTransactionDb
                            {
                                Amount = schedulePayment.Amount != 0
                                    ? schedulePayment.Amount
                                    : dbTransaction.Amount,

                                TipAmount = schedulePayment.TipAmount != 0
                                    ? schedulePayment.TipAmount
                                    : dbTransaction.TipAmount,

                                PaymentSourceID = FormatValue.NotEmptyValue(schedulePayment.PaymentSourceID)
                                    ? schedulePayment.PaymentSourceID
                                    : dbTransaction.PaymentSourceID,

                                PaymentSourceType = FormatValue.NotEmptyValue(schedulePayment.PaymentSourceType)
                                    ? schedulePayment.PaymentSourceType
                                    : dbTransaction.PaymentSourceType,

                                PaymentSourceName = paymentSourceName,

                                LastUpdate = DefaultValue.UtcNow()
                            });
                    }
                }

                await PaymentOperation.RefreshSchedulePaymentCacheAsync(
                    dbItem.PayerAccountID,
                    _email,
                    _context,
                    false);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentScheduler::UpdateMySchedulePaymentAsync", ex, _context);
                throw;
            }
        }

        public static async Task MarkProcessingAsync(
            string schedulePaymentTransactionID,
            string transactionID,
            string settlementID,
            string reason,
            ILambdaContext context)
        {
            // The success/failure webhook can arrive before this worker finishes.
            // Only an unfinished occurrence may be marked processing.
            var request = ScheduledPaymentStateUpdates.Processing(
                schedulePaymentTransactionID, transactionID, settlementID, reason);
            using var client = DbCRUD<SchedulePaymentTransactionDb>.DBClient(context);
            try
            {
                await client.UpdateItemAsync(request);
            }
            catch (ConditionalCheckFailedException)
            {
                var current = await client.GetItemAsync(new GetItemRequest
                {
                    TableName = request.TableName,
                    Key = request.Key,
                    ConsistentRead = true
                });
                if (current.Item != null && current.Item.TryGetValue("StatusState", out var status) &&
                    ScheduledPaymentStateUpdates.IsTerminal(status.S))
                {
                    Logger.LogLine($"Skipped late processing update. SchedulePaymentTransactionID={schedulePaymentTransactionID}, Status={status.S}", context);
                    return;
                }
                throw;
            }
        }

        public static async Task MarkPendingAsync(
            string schedulePaymentTransactionID,
            string reason,
            ILambdaContext context)
        {
            await DbCRUD<SchedulePaymentTransactionDb>.UpdateAsync(
                schedulePaymentTransactionID,
                context,
                put: () => new SchedulePaymentTransactionDb
                {
                    StatusState = TransactionStatus.StatusToString(TransactionStatus.Status.Pending),
                    StatusReason = reason,
                    LastUpdate = DefaultValue.UtcNow()
                });
        }

        public static async Task<string>
            CreateNextSchedulePaymentTransactionAsync(
                string fromSchedulePaymentTransactionID,
                ILambdaContext context)
        {
            if (FormatValue.EmptyValue(
                    fromSchedulePaymentTransactionID))
            {
                Logger.Info(
                    "CreateNextSchedulePaymentTransactionAsync skipped. " +
                    "FromSchedulePaymentTransactionID is empty.",
                    context);

                return DefaultValue.EMPTY_STRING;
            }

            SchedulePaymentTransactionDb current =
                await DbCRUD<SchedulePaymentTransactionDb>.ReadAsync(
                    fromSchedulePaymentTransactionID,
                    context);

            if (FormatValue.IsNull(current))
            {
                Logger.Info(
                    $"CreateNextSchedulePaymentTransactionAsync skipped. " +
                    $"Current transaction was not found. " +
                    $"transaction_id={fromSchedulePaymentTransactionID}",
                    context);

                return DefaultValue.EMPTY_STRING;
            }

            TransactionStatus.Status currentStatus =
                TransactionStatus.StringToStatus(
                    current.StatusState);

            bool paymentSucceeded =
                currentStatus ==
                    TransactionStatus.Status.Succeeded ||
                currentStatus ==
                    TransactionStatus.Status.Success;

            if (!paymentSucceeded)
            {
                Logger.Info(
                    $"CreateNextSchedulePaymentTransactionAsync skipped. " +
                    $"Current transaction is not successful. " +
                    $"transaction_id=" +
                    $"{current.SchedulePaymentTransactionID}, " +
                    $"status_raw={current.StatusState ?? "<null>"}, " +
                    $"status_converted={currentStatus}",
                    context);

                return DefaultValue.EMPTY_STRING;
            }

            if (FormatValue.EmptyValue(current.SchedulePaymentID))
            {
                Logger.Info(
                    $"CreateNextSchedulePaymentTransactionAsync skipped. " +
                    $"SchedulePaymentID is empty. " +
                    $"transaction_id=" +
                    $"{current.SchedulePaymentTransactionID}",
                    context);

                return DefaultValue.EMPTY_STRING;
            }

            SchedulePaymentDb schedule =
                await DbCRUD<SchedulePaymentDb>.ReadAsync(
                    current.SchedulePaymentID,
                    context);

            if (FormatValue.IsNull(schedule))
            {
                Logger.Info(
                    $"CreateNextSchedulePaymentTransactionAsync skipped. " +
                    $"SchedulePayment was not found. " +
                    $"schedule_payment_id={current.SchedulePaymentID}, " +
                    $"transaction_id=" +
                    $"{current.SchedulePaymentTransactionID}",
                    context);

                return DefaultValue.EMPTY_STRING;
            }

            StatusStateType.Type scheduleStatus =
                StatusStateType.StringToStatus(
                    schedule.StatusState);

            if (scheduleStatus ==
                StatusStateType.Type.Canceled)
            {
                Logger.Info(
                    $"CreateNextSchedulePaymentTransactionAsync skipped. " +
                    $"SchedulePayment is canceled. " +
                    $"schedule_payment_id={current.SchedulePaymentID}, " +
                    $"status_raw={schedule.StatusState ?? "<null>"}, " +
                    $"status_converted={scheduleStatus}",
                    context);

                return DefaultValue.EMPTY_STRING;
            }

            SchedulePayment schedulePayment =
                await PaymentOperation.SchedulePaymentFromDbAsync(
                    schedule,
                    context);

            if (FormatValue.IsNull(schedulePayment))
            {
                Logger.Info(
                    $"CreateNextSchedulePaymentTransactionAsync skipped. " +
                    $"SchedulePayment could not be converted from database. " +
                    $"schedule_payment_id={current.SchedulePaymentID}, " +
                    $"transaction_id=" +
                    $"{current.SchedulePaymentTransactionID}",
                    context);

                return DefaultValue.EMPTY_STRING;
            }

            CarryForwardTransactionSettings(
                schedulePayment,
                current);

            DateTime fromDate =
                current.ScheduleDueDate ??
                current.ProcessedDate ??
                DateTime.UtcNow;

            DateTime? nextDueDate =
                ComputeNextDueDate(
                    schedulePayment,
                    fromDate);

            if (FormatValue.DateUndefined(nextDueDate))
            {
                Logger.Info(
                    $"CreateNextSchedulePaymentTransactionAsync skipped. " +
                    $"Next due date could not be calculated. " +
                    $"schedule_payment_id={current.SchedulePaymentID}, " +
                    $"transaction_id=" +
                    $"{current.SchedulePaymentTransactionID}, " +
                    $"from_date={fromDate:O}",
                    context);

                return DefaultValue.EMPTY_STRING;
            }

            if (FormatValue.NotNull(schedulePayment.EndDate) &&
                nextDueDate.Value.Date >
                    schedulePayment.EndDate.Value.Date)
            {
                Logger.Info(
                    $"CreateNextSchedulePaymentTransactionAsync skipped. " +
                    $"Next due date is after the schedule end date. " +
                    $"schedule_payment_id={current.SchedulePaymentID}, " +
                    $"transaction_id=" +
                    $"{current.SchedulePaymentTransactionID}, " +
                    $"next_due_date={nextDueDate.Value:yyyy-MM-dd}, " +
                    $"end_date=" +
                    $"{schedulePayment.EndDate.Value:yyyy-MM-dd}",
                    context);

                return DefaultValue.EMPTY_STRING;
            }

            Logger.Info(
                $"CreateNextSchedulePaymentTransactionAsync creating next " +
                $"transaction. " +
                $"schedule_payment_id={current.SchedulePaymentID}, " +
                $"from_transaction_id=" +
                $"{current.SchedulePaymentTransactionID}, " +
                $"from_date={fromDate:yyyy-MM-dd}, " +
                $"next_due_date={nextDueDate.Value:yyyy-MM-dd}",
                context);

            string nextSchedulePaymentTransactionID =
                await CreatePaymentTransactionAsync(
                    current.SchedulePaymentTransactionID,
                    nextDueDate.Value,
                    schedulePayment,
                    context);

            if (FormatValue.EmptyValue(
                    nextSchedulePaymentTransactionID))
            {
                Logger.Info(
                    $"CreateNextSchedulePaymentTransactionAsync failed to " +
                    $"create or find the next transaction. " +
                    $"schedule_payment_id={current.SchedulePaymentID}, " +
                    $"from_transaction_id=" +
                    $"{current.SchedulePaymentTransactionID}, " +
                    $"next_due_date={nextDueDate.Value:yyyy-MM-dd}",
                    context);

                return DefaultValue.EMPTY_STRING;
            }

            await UpdateScheduleNextDuePaymentIDAsync(
                current.SchedulePaymentID,
                nextSchedulePaymentTransactionID,
                context);

            Logger.Info(
                $"CreateNextSchedulePaymentTransactionAsync completed. " +
                $"schedule_payment_id={current.SchedulePaymentID}, " +
                $"from_transaction_id=" +
                $"{current.SchedulePaymentTransactionID}, " +
                $"next_transaction_id=" +
                $"{nextSchedulePaymentTransactionID}, " +
                $"next_due_date={nextDueDate.Value:yyyy-MM-dd}",
                context);

            return nextSchedulePaymentTransactionID;
        }

        private static void CarryForwardTransactionSettings(
            SchedulePayment schedulePayment,
            SchedulePaymentTransactionDb current)
        {
            if (FormatValue.IsNull(schedulePayment) ||
                FormatValue.IsNull(current))
            {
                return;
            }

            schedulePayment.PaymentSourceID = current.PaymentSourceID;
            schedulePayment.PaymentSourceType = current.PaymentSourceType;
            schedulePayment.PaymentSourceName = current.PaymentSourceName;

            schedulePayment.PayerCoverFees = current.PayerCoverAmount > 0;
            schedulePayment.PayerCoverAmount = current.PayerCoverAmount;

            schedulePayment.EmailLink = current.EmailLink;
        }

        public static async Task<string>
            EnsureNextSchedulePaymentTransactionAsync(
                string schedulePaymentTransactionID,
                ILambdaContext context)
        {
            if (FormatValue.EmptyValue(schedulePaymentTransactionID))
            {
                Logger.Info(
                    "EnsureNextSchedulePaymentTransactionAsync skipped. " +
                    "SchedulePaymentTransactionID is empty.",
                    context);

                return DefaultValue.EMPTY_STRING;
            }

            SchedulePaymentTransactionDb current =
                await DbCRUD<SchedulePaymentTransactionDb>.ReadAsync(
                    schedulePaymentTransactionID,
                    context);

            if (FormatValue.IsNull(current))
            {
                Logger.Info(
                    $"EnsureNextSchedulePaymentTransactionAsync skipped. " +
                    $"Transaction was not found. " +
                    $"id={schedulePaymentTransactionID}",
                    context);

                return DefaultValue.EMPTY_STRING;
            }

            TransactionStatus.Status currentStatus =
                TransactionStatus.StringToStatus(
                    current.StatusState);

            Logger.Info(
                $"EnsureNextSchedulePaymentTransactionAsync started. " +
                $"transaction_id={current.SchedulePaymentTransactionID}, " +
                $"schedule_payment_id={current.SchedulePaymentID}, " +
                $"status_raw={current.StatusState ?? "<null>"}, " +
                $"status_converted={currentStatus}, " +
                $"due_date={current.DueDate ?? "<null>"}",
                context);

            /*
             * StringToStatus currently converts "succeeded" to Success.
             * Support both enum values so successful ACH transactions are
             * allowed to create the next scheduled payment.
             */
            bool paymentSucceeded =
                currentStatus == TransactionStatus.Status.Succeeded ||
                currentStatus == TransactionStatus.Status.Success;

            if (!paymentSucceeded)
            {
                Logger.Info(
                    $"EnsureNextSchedulePaymentTransactionAsync skipped. " +
                    $"Current transaction is not successful. " +
                    $"id={current.SchedulePaymentTransactionID}, " +
                    $"status_raw={current.StatusState ?? "<null>"}, " +
                    $"status_converted={currentStatus}",
                    context);

                return DefaultValue.EMPTY_STRING;
            }

            /*
             * First check whether a next transaction was already created.
             * This keeps webhook retries and duplicate Lambda invocations
             * idempotent.
             */
            SchedulePaymentTransactionDb existingNext =
                await GetNextPaymentByParentAsync(
                    current.SchedulePaymentTransactionID,
                    context);

            if (FormatValue.NotNull(existingNext))
            {
                await UpdateScheduleNextDuePaymentIDAsync(
                    current.SchedulePaymentID,
                    existingNext.SchedulePaymentTransactionID,
                    context);

                Logger.Info(
                    $"EnsureNextSchedulePaymentTransactionAsync found " +
                    $"existing next transaction. " +
                    $"from={current.SchedulePaymentTransactionID}, " +
                    $"next={existingNext.SchedulePaymentTransactionID}, " +
                    $"next_due_date={existingNext.DueDate ?? "<null>"}",
                    context);

                return existingNext.SchedulePaymentTransactionID;
            }

            /*
             * No existing next transaction was found, so create it.
             */
            string nextSchedulePaymentTransactionID =
                await CreateNextSchedulePaymentTransactionAsync(
                    current.SchedulePaymentTransactionID,
                    context);

            if (FormatValue.EmptyValue(
                    nextSchedulePaymentTransactionID))
            {
                Logger.Info(
                    $"EnsureNextSchedulePaymentTransactionAsync no next " +
                    $"transaction needed. " +
                    $"from={current.SchedulePaymentTransactionID}, " +
                    $"schedule_payment_id={current.SchedulePaymentID}",
                    context);

                return DefaultValue.EMPTY_STRING;
            }

            /*
             * Make sure the parent SchedulePayment record points to the
             * newly created transaction.
             */
            await UpdateScheduleNextDuePaymentIDAsync(
                current.SchedulePaymentID,
                nextSchedulePaymentTransactionID,
                context);

            Logger.Info(
                $"EnsureNextSchedulePaymentTransactionAsync completed. " +
                $"from={current.SchedulePaymentTransactionID}, " +
                $"next={nextSchedulePaymentTransactionID}, " +
                $"schedule_payment_id={current.SchedulePaymentID}",
                context);

            return nextSchedulePaymentTransactionID;
        }

        public static async Task<TransactionResult> HandleExistingProcessingStateAsync(
            SchedulePaymentTransactionDb dbTx,
            string requestLeaseId,
            ILambdaContext context)
        {
            if (dbTx == null)
                return null;

            if (TransactionStatus.StringToStatus(dbTx.StatusState) !=
                TransactionStatus.Status.Processing)
            {
                return null;
            }

            bool sameLease =
                !string.IsNullOrWhiteSpace(requestLeaseId) &&
                string.Equals(
                    dbTx.ProcessingLeaseID,
                    requestLeaseId.Trim(),
                    StringComparison.Ordinal);

            if (sameLease)
            {
                // This worker owns the lease. Continue processing.
                return null;
            }

            if (dbTx.ProcessingExpireDate.HasValue &&
                dbTx.ProcessingExpireDate.Value <= DateTime.UtcNow)
            {
                // Expired lease can be reclaimed later.
                return null;
            }

            await Task.CompletedTask;

            return new TransactionResult
            {
                Status = TransactionStatus.StatusToString(TransactionStatus.Status.Pending),
                StatusMessage =
                    $"Scheduled payment is currently processing. Lease expires at {dbTx.ProcessingExpireDate:yyyy-MM-dd HH:mm:ssZ}"
            };
        }

        public static async Task ResetForReprocessingAsync(
            string schedulePaymentTransactionID,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(schedulePaymentTransactionID))
                return;

            await DbCRUD<SchedulePaymentTransactionDb>.UpdateAsync(
                schedulePaymentTransactionID,
                context,
                put: () => new SchedulePaymentTransactionDb
                {
                    StatusState = TransactionStatus.StatusToString(
                        TransactionStatus.Status.Scheduled),

                    TransactionID = DefaultValue.EMPTY_STRING,
                    ProcessingLeaseID = DefaultValue.EMPTY_STRING,
                    ProcessingStartedDate = null,
                    ProcessingExpireDate = null,
                    ProcessingCompletedDate = null,
                    LastUpdate = DefaultValue.UtcNow()
                });
        }

    }
}