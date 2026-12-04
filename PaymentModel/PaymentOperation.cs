using Amazon;
using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.Account.Model;
using ScanPay.DataModel.Model;
using ScanPay.Notification.Model;
using ScanPay.Organization.Model;
using ScanPay.Payment.Model;
using ScanPay.Processor.Model;
using ScanPay.QRCode.Model;
using ScanPay.Queue.Model;
using ScanPay.Subscription.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using ScanPay.Wallet.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;
using Profile = ScanPay.Account.Model.Profile;
using SubscriptionInfo = ScanPay.DataModel.Model.SubscriptionInfo;

namespace ScanPay.Payment.Model
{
    public class PaymentOperation : BaseLambdaClass
    {
        public static async Task<string> ProcessTaxReceiptAsync(
            string transactionType,
            string email,
            string templateName,
            Dictionary<string, object> tokenValues,
            TransactionDetails details,
            ILambdaContext context)
        {
            string receiptPdfUrl = DefaultValue.EMPTY_STRING;

            try
            {
                if (FormatValue.NotNull(details))
                {
                    TaxReceiptMaker maker = new TaxReceiptMaker(context);
                    string receiptHtml = await maker.GetReceiptHtmlAsync(templateName, tokenValues);

                    if (FormatValue.NotEmptyValue(receiptHtml))
                    {
                        receiptPdfUrl = await maker.ConvertReceiptHtmlToPdfAsync(
                            email,
                            details.AccountID,
                            details.TransactionID,
                            transactionType,
                            receiptHtml);

                        TaxReceiptDb dbTaxReceipt = new TaxReceiptDb()
                        {
                            TaxReceiptID = details.TransactionID,
                            Email = email,
                            OrderID = details.OrderID,
                            PayerAccountID = details.AccountID,
                            PayeeAccountID = details.SourceOwnerID,
                            TransactionType = details.TransactionType,
                            PDFUrl = receiptPdfUrl,
                            Runway = GetAlias(context),
                            AppName = GetAliasApp(context)
                        };

                        await DbCRUD<TaxReceiptDb>.CreateAsync(dbTaxReceipt, context);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentOperation::ProcessTaxReceiptAsync", ex, context);
                throw;
            }

            return receiptPdfUrl;
        }

        public static async Task StartSubscriptionBillingAsync(
            string accountID,
            SubscriptionInfo subscriptionInfo,
            string promoCode,
            string referrereCode,
            ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(accountID) && FormatValue.NotNull(subscriptionInfo))
                {
                    if (FormatValue.NotEmptyValue(subscriptionInfo.BillingID))
                    {
                        throw ResponseStatusFactory.Conflict($"Subscription for account({accountID}) has already been scheduled!");
                    }

                    SubscriptionPayload data = new SubscriptionPayload()
                    {
                        AccountID = accountID,
                        BillingCycle = subscriptionInfo.BillingCycle,
                        Subscription = subscriptionInfo.Subscription,
                        PromoCode = promoCode,
                        ReferrerCode = referrereCode
                    };

                    QueuePayload payload = new QueuePayload()
                    {
                        QueueName = QueueName.NameToString(QueueName.Name.ProcessPayment),
                        AppName = AWSBaseClass.GetAliasApp(context),
                        Runway = AWSBaseClass.GetAlias(context),
                        Data = JsonConvert.SerializeObject(data),
                        Type = PayloadType.TypeToString(PayloadType.Type.ProcessSubscription)
                    };

                    await QueueHandling.PutOnQueueAsync(QueueName.Name.ProcessPayment, payload, context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentOperation::StartSubscriptionBillingAsync", ex, context);
                throw;
            }
        }

        public static async Task<bool> StopSubscriptionBillingAsync(string accountID, ILambdaContext context)
        {
            bool billingRemoved = false;

            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
                    if (FormatValue.NotNull(dbAccount) && FormatValue.NotNull(dbAccount.SubscriptionInfo))
                    {
                        if (FormatValue.EmptyValue(dbAccount.SubscriptionInfo.BillingID))
                        {
                            throw ResponseStatusFactory.Failed($"Subscription has not been scheduled for billing - accountID{accountID}!");
                        }

                        DeleteSchedulePaymentRequest deleteSchedulePaymentRequest = new DeleteSchedulePaymentRequest()
                        {
                            AccountID = accountID,
                            SchedulePaymentID = dbAccount.SubscriptionInfo.BillingID
                        };

                        await InvokeAsync(
                            "scanpay_delete_schedule_payment",
                            JsonConvert.SerializeObject(deleteSchedulePaymentRequest),
                            context);

                        billingRemoved = true;
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentOperation::StopSubscriptionBillingAsync", ex, context);
                throw;
            }

            return billingRemoved;
        }

        public static async Task<SchedulePayment> SchedulePaymentFromDbAsync(SchedulePaymentDb dbItem, ILambdaContext context)
        {
            if (FormatValue.IsNull(dbItem))
                return null;

            string payeeAccountName = dbItem.PayeeAccountName;
            string targetSourceName = dbItem.TargetSourceName;

            if (FormatValue.EmptyValue(payeeAccountName))
            {
                payeeAccountName = await OrganizationOperation.GetOrganizationDisplayNameAsync(dbItem.PayeeAccountID, context);
                await DbCRUD<SchedulePaymentDb>.UpdateAsync(dbItem.SchedulePaymentID, context, put: () =>
                    new SchedulePaymentDb
                    {
                        PayeeAccountName = payeeAccountName,
                        LastUpdate = DefaultValue.UtcNow()
                    });
            }

            if (FormatValue.EmptyValue(targetSourceName))
            {
                if ((SchedulePaymentType.StringToType(dbItem.ScheduleType) == SchedulePaymentType.Type.Donation) ||
                    (SchedulePaymentType.StringToType(dbItem.ScheduleType) == SchedulePaymentType.Type.Pledge))
                {
                    targetSourceName = await CampaignOperation.GetCampaignNameAsync(dbItem.TargetSourceID, context);
                    await DbCRUD<SchedulePaymentDb>.UpdateAsync(dbItem.SchedulePaymentID, context, put: () =>
                        new SchedulePaymentDb
                        {
                            TargetSourceName = targetSourceName,
                            LastUpdate = DefaultValue.UtcNow()
                        });
                }
            }
            return new SchedulePayment()
            {
                SocialPostID = dbItem.SocialPostID,
                SmsMessageID = dbItem.SmsMessageID,
                PayeeAccountID = dbItem.PayeeAccountID,
                PayerAccountID = dbItem.PayerAccountID,
                Description = dbItem.Description,
                CreateDate = dbItem.CreateDate,
                Amount = dbItem.Amount,
                TipAmount = dbItem.TipAmount,
                TipPercent = dbItem.TipPercent,
                TargetSourceType = dbItem.TargetSourceType,
                EndDate = dbItem.EndDate,
                Frequency = dbItem.Frequency,
                PaymentSourceID = dbItem.PaymentSourceID,
                PaymentSourceName = dbItem.PaymentSourceName,
                PaymentSourceType = dbItem.PaymentSourceType,
                StartDate = dbItem.StartDate,
                TargetSourceID = dbItem.TargetSourceID,
                TargetSourceName = targetSourceName,
                StatusState = dbItem.StatusState,
                SchedulePaymentID = dbItem.SchedulePaymentID,
                AppName = dbItem.AppName,
                Runway = dbItem.Runway,
                ScheduleType = dbItem.ScheduleType,
                PayeeAccountName = payeeAccountName,
                DonorContactID = dbItem.DonorContactID,
                EmailLink = dbItem.EmailLink,
                Processor = dbItem.Processor,
                PayerCoverAmount = dbItem.PayerCoverAmount,
                NextDuePaymentID = dbItem.NextDuePaymentID,
                PayerCoverFees = dbItem.PayerCoverFees,
            };
        }

        public static async Task<List<SchedulePayment>> GetSchedulePaymentsAsync(
            string payerAccountID,
            ILambdaContext context,
            bool useCache = true)
        {
            List<SchedulePayment> modifiedPayments = new List<SchedulePayment>();
            List<SchedulePayment> payments = null;

            try
            {
                if (FormatValue.NotEmptyValue(payerAccountID))
                {
                    if (useCache)
                    {
                        payments = MemcachedStore.Get<List<SchedulePayment>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.USER_SCHEDULE_PAYMENTS_FORMAT_KEY, payerAccountID),
                            context);
                    }

                    if (FormatValue.IsNull(payments))
                    {
                        payments = new List<SchedulePayment>();

                        var attrValues = new Dictionary<string, AttributeValue>
                        {
                            [":v_PayerAccountID"] = new AttributeValue(payerAccountID)
                        };

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "SchedulePayment",
                            IndexName = "PayerAccountID-index",
                            KeyConditionExpression = "PayerAccountID = :v_PayerAccountID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<SchedulePaymentDb> paymentDbs = DbCRUD<SchedulePaymentDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(paymentDbs))
                        {
                            await foreach (SchedulePaymentDb paymentDb in paymentDbs)
                            {
                                SchedulePayment mapped = await SchedulePaymentFromDbAsync(paymentDb, context);
                                if (FormatValue.NotNull(mapped))
                                {
                                    payments.Add(mapped);
                                }
                            }
                        }

                        if (useCache)
                        {
                            MemcachedStore.AddOrUpdate(
                                MemcachedStore.GetCacheKey(MemcachedStore.USER_SCHEDULE_PAYMENTS_FORMAT_KEY, payerAccountID),
                                payments,
                                context);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentOperation::GetSchedulePaymentsAsync", ex, context);
                throw;
            }

            if (FormatValue.NotNull(payments))
            {
                foreach (SchedulePayment payment in payments)
                {
                    if (FormatValue.IsEqual(payment.TargetSourceType, TransactionType.TypeToString(TransactionType.Type.Offering)))
                    {
                        payment.TargetSourceType = TransactionType.TypeToString(TransactionType.Type.Donate);
                    }

                    if (FormatValue.IsEqual(payment.ScheduleType, TransactionType.TypeToString(TransactionType.Type.Offering)))
                    {
                        payment.ScheduleType = TransactionType.TypeToString(TransactionType.Type.Donate);
                    }

                    modifiedPayments.Add(payment);
                }
            }

            return modifiedPayments;
        }

        public static async Task<List<SchedulePayment>> GetSchedulePaymentsAsync(
            string payerAccountID,
            string scheduleType,
            ILambdaContext context,
            bool useCache = true)
        {
            List<SchedulePayment> scheduleTypePayments = new List<SchedulePayment>();

            try
            {
                List<SchedulePayment> payments = await GetSchedulePaymentsAsync(payerAccountID, context, useCache);
                if (FormatValue.NotNull(payments))
                {
                    foreach (SchedulePayment payment in payments)
                    {
                        if (FormatValue.IsEqual(payment.ScheduleType, scheduleType))
                        {
                            scheduleTypePayments.Add(payment);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentOperation::GetSchedulePaymentsAsync(scheduleType)", ex, context);
                throw;
            }
            return scheduleTypePayments;
        }

        public static async Task<List<SchedulePayment>> GetSchedulePaymentsByStatusAsync(string statusState, ILambdaContext context)
        {
            List<SchedulePayment> payments = new List<SchedulePayment>();

            try
            {
                if (FormatValue.NotEmptyValue(statusState))
                {
                    var attrValues = new Dictionary<string, AttributeValue>
                    {
                        [":v_StatusState"] = new AttributeValue(statusState)
                    };

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "SchedulePayment",
                        IndexName = "StatusState-index",
                        KeyConditionExpression = "StatusState = :v_StatusState",
                        ExpressionAttributeValues = attrValues,
                    };

                    IAsyncEnumerable<SchedulePaymentDb> paymentDbs = DbCRUD<SchedulePaymentDb>.QueryAsync(request, context);
                    if (FormatValue.NotNull(paymentDbs))
                    {
                        await foreach (SchedulePaymentDb paymentDb in paymentDbs)
                        {
                            SchedulePayment mapped = await SchedulePaymentFromDbAsync(paymentDb, context);
                            if (FormatValue.NotNull(mapped))
                            {
                                payments.Add(mapped);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentOperation::GetSchedulePaymentsByStatusAsync", ex, context);
                throw;
            }

            return payments;
        }

        public static async Task RefreshSchedulePaymentCacheAsync(
            string payerAccountID,
            string email,
            ILambdaContext context,
            bool checkCacheExists = true)
        {
            List<SchedulePayment> payments = null;

            string usePayerAccountID = FormatValue.NotEmptyValue(payerAccountID) ? payerAccountID : email;
            if (FormatValue.EmptyValue(usePayerAccountID))
                return;

            if (checkCacheExists)
            {
                payments = MemcachedStore.Get<List<SchedulePayment>>(
                    MemcachedStore.GetCacheKey(MemcachedStore.USER_SCHEDULE_PAYMENTS_FORMAT_KEY, usePayerAccountID),
                    context);
            }

            if (FormatValue.NotNull(payments) || !checkCacheExists)
            {
                payments = await GetSchedulePaymentsAsync(usePayerAccountID, context, false) ?? new List<SchedulePayment>();

                MemcachedStore.AddOrUpdate(
                    MemcachedStore.GetCacheKey(MemcachedStore.USER_SCHEDULE_PAYMENTS_FORMAT_KEY, usePayerAccountID),
                    payments,
                    context);
            }
        }

        public static async Task RemoveSchedulePaymentAsync(
            string payerAccountID,
            string email,
            string schedulePaymentID,
            ILambdaContext context)
        {
            try
            {
                if (FormatValue.EmptyValue(schedulePaymentID))
                    return;

                SchedulePaymentDb dbPayment = await DbCRUD<SchedulePaymentDb>.ReadAsync(schedulePaymentID, context);
                if (FormatValue.IsNull(dbPayment))
                    return;

                await DbCRUD<SchedulePaymentDb>.DeleteAsync(schedulePaymentID, context);
                await RefreshSchedulePaymentCacheAsync(payerAccountID, email, context, false);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentOperation::RemoveSchedulePaymentAsync", ex, context);
                throw;
            }
        }

        public static async Task<SchedulePayment> GetSchedulePaymentAsync(
            string payerAccountID,
            string schedulePaymentID,
            ILambdaContext context,
            bool useCache = true)
        {
            if (FormatValue.EmptyValue(payerAccountID) || FormatValue.EmptyValue(schedulePaymentID))
                return null;

            List<SchedulePayment> payments = await GetSchedulePaymentsAsync(payerAccountID, context, useCache);
            if (FormatValue.IsNull(payments))
                return null;

            return payments.Find(item => FormatValue.IsEqual(item.SchedulePaymentID, schedulePaymentID));
        }

        public static async Task<Settlement> GetSettlementByChargeIdAsync(
            string chargeID,
            ILambdaContext context)
        {
            const string operation = "PaymentOperation::GetSettlementByChargeIdAsync";
            const string indexName = "ChargeID-index";
            const string keyName = "ChargeID";

            var normalizedChargeID = DynamoIndexKeyGuard.NormalizeString(chargeID);

            if (FormatValue.EmptyValue(normalizedChargeID))
            {
                context?.Logger.LogLine(
                    $"[{operation}] Skipping Settlement lookup because ChargeID is empty.");

                return null;
            }

            try
            {
                var attrValues = new Dictionary<string, AttributeValue>
                {
                    [":v_ChargeID"] = new AttributeValue
                    {
                        S = normalizedChargeID
                    }
                };

                var request = new QueryRequest
                {
                    TableName = "Settlement",
                    IndexName = indexName,
                    KeyConditionExpression = $"{keyName} = :v_ChargeID",
                    ExpressionAttributeValues = attrValues,
                    Limit = 1
                };

                IAsyncEnumerable<SettlementDb> settlementDbs =
                    DbCRUD<SettlementDb>.QueryAsync(request, context);

                if (FormatValue.IsNull(settlementDbs))
                    return null;

                await foreach (SettlementDb settlementDb in settlementDbs)
                {
                    return MapSettlement(settlementDb);
                }

                return null;
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(operation, ex, context);
                throw;
            }
        }

        public static async Task<Settlement> GetSettlementByPaymentIntentAsync(string paymentIntentId, ILambdaContext context)
        {
            if (FormatValue.EmptyValue(paymentIntentId))
                return null;

            try
            {
                var attrValues = new Dictionary<string, AttributeValue>
                {
                    [":v_PaymentIntentID"] = new AttributeValue(paymentIntentId)
                };

                var request = new QueryRequest
                {
                    TableName = "Settlement",
                    IndexName = "PaymentIntentID-index",
                    KeyConditionExpression = "PaymentIntentID = :v_PaymentIntentID",
                    ExpressionAttributeValues = attrValues,
                    Limit = 1
                };

                IAsyncEnumerable<SettlementDb> settlementDbs = DbCRUD<SettlementDb>.QueryAsync(request, context);
                if (FormatValue.IsNull(settlementDbs))
                    return null;

                await foreach (SettlementDb settlementDb in settlementDbs)
                {
                    return MapSettlement(settlementDb);
                }

                return null;
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentOperation::GetSettlementByPaymentIntentAsync", ex, context);
                throw;
            }
        }

        public static async Task UpdateSettlementChargeIdAsync(string settlementId, string chargeId, ILambdaContext context)
        {
            if (FormatValue.EmptyValue(settlementId) || FormatValue.EmptyValue(chargeId))
                return;

            try
            {
                SettlementDb dbSettlement = await DbCRUD<SettlementDb>.ReadAsync(settlementId, context);
                if (FormatValue.NotNull(dbSettlement))
                {
                    await DbCRUD<SettlementDb>.UpdateAsync(settlementId, context, put: () =>
                        new SettlementDb
                        {
                            ChargeID = chargeId,
                            LastUpdate = DefaultValue.UtcNow()
                        });
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentOperation::UpdateSettlementChargeIdAsync", ex, context);
                throw;
            }
        }

        private static Settlement MapSettlement(SettlementDb settlementDb)
        {
            return new Settlement()
            {
                Amount = settlementDb.Amount,
                AppName = settlementDb.AppName,
                ChargeID = settlementDb.ChargeID,
                DisputeClosedDate = settlementDb.DisputeClosedDate,
                DisputeCreatedDate = settlementDb.DisputeCreatedDate,
                DisputeStatusState = settlementDb.DisputeStatusState,
                DisputeReason = settlementDb.DisputeReason,
                PayeeAccountID = settlementDb.PayeeAccountID,
                PayeeName = settlementDb.PayeeName,
                PayerAccountID = settlementDb.PayerAccountID,
                PayerEmail = settlementDb.PayerEmail,
                PaymentIntentID = settlementDb.PaymentIntentID,
                Runway = settlementDb.Runway,
                SettlementID = settlementDb.SettlementID,
                StatusState = settlementDb.StatusState,
                DisputeID = settlementDb.DisputeID,
                CreateDate = settlementDb.CreateDate,
                ChargeAmount = settlementDb.ChargeAmount,
                PayerCoverAmount = settlementDb.PayerCoverAmount,
                TipAmount = settlementDb.TipAmount,
                TransactionType = settlementDb.TransactionType,
                DisputeFeeAmount = settlementDb.DisputeFeeAmount,
                DisputeReserveAmount = settlementDb.DisputeReserveAmount,
                DisputeFeeCharged = settlementDb.DisputeFeeCharged,
                DisputeReserveReleased = settlementDb.DisputeReserveReleased,
                DisputeAmountRecouped = settlementDb.DisputeAmountRecouped,
                DisputeResolvedDate = settlementDb.DisputeResolvedDate,
                LastUpdate = settlementDb.LastUpdate,
                DisputeContestFeeAmount = settlementDb.DisputeContestFeeAmount,
                DisputeContestFeeCharged = settlementDb.DisputeContestFeeCharged,
                DisputeContested = settlementDb.DisputeContested,
                DisputeAccepted = settlementDb.DisputeAccepted
            };
        }

        public static async Task UpdateSettlementAsync(
            string settlementID,
            Settlement settlement,
            ILambdaContext context)
        {
            try
            {
                if (FormatValue.EmptyValue(settlementID) || FormatValue.IsNull(settlement))
                    return;

                SettlementDb dbSettlement =
                    await DbCRUD<SettlementDb>.ReadAsync(settlementID, context);

                if (FormatValue.IsNull(dbSettlement))
                    return;

                await DbCRUD<SettlementDb>.UpdateAsync(settlementID, context, put: () =>
                    new SettlementDb
                    {
                        DisputeID = FormatValue.NotEmptyValue(settlement.DisputeID)
                            ? settlement.DisputeID
                            : dbSettlement.DisputeID,

                        DisputeReason = FormatValue.NotEmptyValue(settlement.DisputeReason)
                            ? settlement.DisputeReason
                            : dbSettlement.DisputeReason,

                        DisputeStatusState = FormatValue.NotEmptyValue(settlement.DisputeStatusState)
                            ? settlement.DisputeStatusState
                            : dbSettlement.DisputeStatusState,

                        DisputeClosedDate = FormatValue.NotNull(settlement.DisputeClosedDate)
                            ? settlement.DisputeClosedDate
                            : dbSettlement.DisputeClosedDate,

                        DisputeCreatedDate = FormatValue.NotNull(settlement.DisputeCreatedDate)
                            ? settlement.DisputeCreatedDate
                            : dbSettlement.DisputeCreatedDate,

                        DisputeResolvedDate = FormatValue.NotNull(settlement.DisputeResolvedDate)
                            ? settlement.DisputeResolvedDate
                            : dbSettlement.DisputeResolvedDate,

                        DisputeFeeAmount = settlement.DisputeFeeAmount > 0
                            ? settlement.DisputeFeeAmount
                            : dbSettlement.DisputeFeeAmount,

                        DisputeReserveAmount = settlement.DisputeReserveAmount > 0
                            ? settlement.DisputeReserveAmount
                            : dbSettlement.DisputeReserveAmount,

                        DisputeContestFeeAmount = settlement.DisputeContestFeeAmount > 0
                            ? settlement.DisputeContestFeeAmount
                            : dbSettlement.DisputeContestFeeAmount,

                        DisputeFeeCharged =
                            settlement.DisputeFeeCharged || dbSettlement.DisputeFeeCharged,

                        DisputeAmountRecouped =
                            settlement.DisputeAmountRecouped || dbSettlement.DisputeAmountRecouped,

                        DisputeReserveReleased =
                            settlement.DisputeReserveReleased || dbSettlement.DisputeReserveReleased,

                        DisputeContestFeeCharged =
                            settlement.DisputeContestFeeCharged || dbSettlement.DisputeContestFeeCharged,

                        DisputeContested =
                            settlement.DisputeContested || dbSettlement.DisputeContested,

                        LastUpdate = DefaultValue.UtcNow()
                    });
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("PaymentOperation::UpdateSettlementAsync", ex, context);
                throw;
            }
        }

        public static async Task<string> CreateSchedulePaymentAsync(
            string accountID,
            string email,
            SchedulePayment schedulePayment,
            ILambdaContext context)
        {
            PaymentScheduler scheduler = new PaymentScheduler(accountID, email, context);
            return await scheduler.CreateSchedulePaymentAsync(schedulePayment);
        }

        public static async Task CancelSchedulePaymentAsync(string schedulePaymentID, string schedulePaymentType, ILambdaContext context)
        {
            PaymentScheduler scheduler = new PaymentScheduler(context);
            await scheduler.CancelSchedulePaymentAsync(schedulePaymentID, schedulePaymentType);
        }

        public static async Task UpdateSchedulePaymentAsync(
            string schedulePaymentType,
            string accountID,
            string email,
            string schedulePaymentID,
            SchedulePayment schedulePayment,
            ILambdaContext context)
        {
            PaymentScheduler scheduler = new PaymentScheduler(accountID, email, context);
            await scheduler.UpdateMySchedulePaymentAsync(schedulePaymentType, schedulePaymentID, schedulePayment);
        }

        public static async Task<string> GetPaymentSourceNameAsync(string paymentMethod, string paymentSourceID, ILambdaContext context)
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

        public static async Task DeleteSchedulePaymentTransactionAsync(
            string accountID,
            string email,
            string schedulePaymentID,
            ILambdaContext context)
        {
            PaymentScheduler scheduler = new PaymentScheduler(accountID, email, context);
            await scheduler.DeleteSchedulePaymentTransactionAsync(accountID, email, schedulePaymentID);
        }

        public static async Task UpdateSchedulePaymentTransactionAsync(
            string accountID,
            string email,
            string schedulePaymentID,
            SchedulePaymentTransaction paymentTransaction,
            ILambdaContext context)
        {
            PaymentScheduler scheduler = new PaymentScheduler(accountID, email, context);
            await scheduler.UpdateSchedulePaymentTransactionAsync(schedulePaymentID, paymentTransaction);
        }

        public static async Task UpdateSchedulePaymentByContactAsync(
            string contactID,
            string email,
            string schedulePaymentID,
            SchedulePayment schedulePayment,
            ILambdaContext context)
        {
            SchedulePaymentDb dbSchedulePayment = await DbCRUD<SchedulePaymentDb>.ReadAsync(schedulePaymentID, context);
            if (FormatValue.IsNull(dbSchedulePayment))
                return;

            await DbCRUD<SchedulePaymentDb>.UpdateAsync(schedulePaymentID, context, put: () =>
                new SchedulePaymentDb
                {
                    EmailLink = schedulePayment.EmailLink ?? false,
                    LastUpdate = DefaultValue.UtcNow()
                });

            if (FormatValue.NotEmptyValue(dbSchedulePayment.NextDuePaymentID) &&
                FormatValue.NotNull(schedulePayment.DueDate))
            {
                if (schedulePayment.DueDate.Value.Date < DefaultValue.UtcNow().Date)
                {
                    throw ResponseStatusFactory.BadRequest("Cannot set due date earlier than today!");
                }

                SchedulePaymentTransactionDb dbScheduledPayment =
                    await DbCRUD<SchedulePaymentTransactionDb>.ReadAsync(dbSchedulePayment.NextDuePaymentID, context);

                if (FormatValue.NotNull(dbScheduledPayment))
                {
                    await DbCRUD<SchedulePaymentTransactionDb>.UpdateAsync(dbSchedulePayment.NextDuePaymentID, context, put: () =>
                        new SchedulePaymentTransactionDb
                        {
                            DueDate = schedulePayment.DueDate.Value.ToString("yyyy-MM-dd"),
                            ScheduleDueDate = schedulePayment.DueDate.Value,
                            LastUpdate = DefaultValue.UtcNow()
                        });
                }
            }

            await RefreshSchedulePaymentCacheAsync(contactID, email, context, false);
        }

        public static async Task DeleteSchedulePaymentAsync(
            string contactID,
            string email,
            string schedulePaymentID,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(schedulePaymentID))
                return;

            SchedulePaymentDb dbSchedulePayment = await DbCRUD<SchedulePaymentDb>.ReadAsync(schedulePaymentID, context);
            if (FormatValue.IsNull(dbSchedulePayment))
                return;

            await DbCRUD<SchedulePaymentDb>.DeleteAsync(schedulePaymentID, context);
            await RefreshSchedulePaymentCacheAsync(contactID, email, context, false);
        }

        public static async Task<CardToken> GetCardTokenInfoAsync(
            TransactionDetails details,
            PaymentInfo paymentInfo,
            ILambdaContext context)
        {
            CardToken cardToken = null;

            if (FormatValue.NotNull(paymentInfo))
            {
                if (paymentInfo.ExistingPaymentSource)
                {
                    if (FormatValue.NotEmptyValue(paymentInfo.SourceID) &&
                        FormatValue.NotEmptyValue(paymentInfo.PayerAccountID))
                    {
                        string accountType = await BaseAccount.GetAccountTypeAsync(paymentInfo.PayerAccountID, context);

                        if (AccountType.StringToType(accountType) != AccountType.Type.Organization)
                        {
                            Profile profile = await BaseAccount.GetProfileAsync(paymentInfo.PayerAccountID, context);
                            if (FormatValue.NotNull(profile))
                            {
                                cardToken = await WalletOperation.GetCardTokenAsync(
                                    paymentInfo.PayerAccountID,
                                    paymentInfo.SourceID,
                                    context);

                                if (FormatValue.NotNull(cardToken))
                                {
                                    cardToken.Email = profile.Email;
                                    cardToken.Name = $"{profile.FirstName} {profile.LastName}";
                                    cardToken.Zip = FormatValue.NotNull(profile.Address) ? profile.Address.PostalCode : DefaultValue.EMPTY_STRING;
                                }
                            }
                        }
                        else
                        {
                            OrganizationProfile profile = await OrganizationOperation.GetProfileAsync(paymentInfo.PayerAccountID, context);
                            if (FormatValue.NotNull(profile) &&
                                FormatValue.NotNull(profile.CareOfs) &&
                                profile.CareOfs.Count > 0)
                            {
                                cardToken = await WalletOperation.GetCardTokenAsync(
                                    paymentInfo.PayerAccountID,
                                    paymentInfo.SourceID,
                                    context);

                                if (FormatValue.NotNull(cardToken))
                                {
                                    cardToken.Email = profile.CareOfs[0].Email;
                                    cardToken.Name = $"{profile.CareOfs[0].Firstname} {profile.CareOfs[0].Lastname}";
                                    cardToken.Zip = FormatValue.NotNull(profile.CareOfs[0].Address)
                                        ? profile.CareOfs[0].Address.PostalCode
                                        : DefaultValue.EMPTY_STRING;
                                }
                            }
                        }
                    }
                }
                else
                {
                    cardToken = new CardToken()
                    {
                        Email = paymentInfo.PayerEmail,
                        Name = paymentInfo.PayerName,
                        Zip = paymentInfo.PayerZip,
                        LastFourDigits = FormatValue.NotNull(details?.CardCharged) ? details.CardCharged.Last4 : DefaultValue.EMPTY_STRING,
                        Brand = FormatValue.NotNull(details?.CardCharged) ? details.CardCharged.Brand : DefaultValue.EMPTY_STRING,
                        Type = FormatValue.NotNull(details?.CardCharged) ? details.CardCharged.Type : DefaultValue.EMPTY_STRING,
                    };
                }
            }

            return cardToken;
        }

        public static async Task<DateTime?> GetSchedulePaymentDueDateAsync(string schedulePaymentID, ILambdaContext context)
        {
            if (FormatValue.EmptyValue(schedulePaymentID))
                return null;

            SchedulePaymentDb dbSchedulePayment = await DbCRUD<SchedulePaymentDb>.ReadAsync(schedulePaymentID, context);
            if (FormatValue.IsNull(dbSchedulePayment) || FormatValue.EmptyValue(dbSchedulePayment.NextDuePaymentID))
                return null;

            SchedulePaymentTransactionDb dbPaymentTransaction =
                await DbCRUD<SchedulePaymentTransactionDb>.ReadAsync(dbSchedulePayment.NextDuePaymentID, context);

            if (FormatValue.IsNull(dbPaymentTransaction) || FormatValue.EmptyValue(dbPaymentTransaction.DueDate))
                return null;

            if (DateTime.TryParseExact(
                dbPaymentTransaction.DueDate,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime parsed))
            {
                return parsed;
            }

            return null;
        }

        // Saving donor answers is not proof that accounting and receipt completion ran.
        public static bool IsPendingIntakeCompletion(TransactionAmountDb transaction) =>
            transaction != null &&
            !string.IsNullOrWhiteSpace(transaction.AdditionalInformationVersion) &&
            string.IsNullOrWhiteSpace(transaction.GivingRecord);
        public static async Task TrackTransactionAmountAsync(
            string transactionID,
            string qrCodeType,
            string qrCodeTypeID,
            string payerEmail,
            string payerAccountID,
            string sponsorAccountID,
            decimal amount,
            ILambdaContext context,
            string processor = "")
        {
            try
            {
                if (FormatValue.EmptyValue(transactionID))
                    return;

                TransactionAmountDb dbItem =
                    await DbCRUD<TransactionAmountDb>.ReadAsync(transactionID, context);

                if (FormatValue.NotNull(dbItem) && !IsPendingIntakeCompletion(dbItem))
                    return;

                string runway = GetAlias(context);
                string campaign = DefaultValue.EMPTY_STRING;
                string campaignID = DefaultValue.EMPTY_STRING;
                string campaignType = DefaultValue.EMPTY_STRING;
                string campaignTypeID = DefaultValue.EMPTY_STRING;

                if (QRCodeTypes.StringToType(qrCodeType, context) == QRCodeTypes.Type.Offering)
                {
                    campaignType = TransactionType.TypeToString(TransactionType.Type.Offering);
                    campaignTypeID = qrCodeTypeID;
                    campaign = "General Fund";
                    campaignID = qrCodeTypeID;
                }
                else if (QRCodeTypes.StringToType(qrCodeType, context) == QRCodeTypes.Type.Campaign)
                {
                    campaignType = TransactionType.TypeToString(TransactionType.Type.Donate);
                    campaignTypeID = qrCodeTypeID;
                    campaign = await CampaignOperation.GetCampaignNameAsync(qrCodeTypeID, context);
                    campaignID = qrCodeTypeID;
                }

                string resolvedProcessor = FormatValue.NotEmptyValue(processor)
                    ? processor
                    : ProcessorType.TypeToString(ProcessorType.Type.Stripe);

                string payoutLookupKey = BuildPayoutLookupKey(
                    sponsorAccountID,
                    qrCodeTypeID,
                    transactionID,
                    resolvedProcessor);

                TransactionAmountDb dbTransactionAmount =
                    new TransactionAmountDb()
                    {
                        Campaign = campaign,
                        CampaignID = campaignID,
                        CampaignType = campaignType,
                        CampaignTypeID = campaignTypeID,
                        Amount = amount,
                        PayerAccountID = payerAccountID,
                        SponsorAccountID = sponsorAccountID,
                        TransactionID = transactionID,
                        Source = qrCodeType,
                        SourceID = qrCodeTypeID,
                        PayerEmail = payerEmail,
                        Runway = runway,
                        Processor = resolvedProcessor,
                        PayoutLookupKey = payoutLookupKey
                    };

                context.Logger.LogInformation(
                    $"PaymentOperation::TrackTransactionAmountAsync creating TransactionAmount. " +
                    $"transactionID={transactionID}, " +
                    $"sponsorAccountID={sponsorAccountID}, " +
                    $"qrCodeTypeID={qrCodeTypeID}, " +
                    $"processor={resolvedProcessor}, " +
                    $"payoutLookupKey={payoutLookupKey}");

                if (dbItem != null)
                {
                    // Patch accounting metadata without replacing the saved donor answers.
                    await DbCRUD<TransactionAmountDb>.UpdateAsync(transactionID, context,
                        put: () => new TransactionAmountDb
                        {
                            Campaign = campaign, CampaignID = campaignID,
                            CampaignType = campaignType, CampaignTypeID = campaignTypeID,
                            Amount = amount, Source = qrCodeType,

                            SourceID = qrCodeTypeID, PayerEmail = payerEmail,
                            Runway = runway, Processor = resolvedProcessor,
                            PayoutLookupKey = payoutLookupKey
                        });
                    // Empty indexed strings become DynamoDB NULL in PocoDynamo updates.
                    // Guest donations have no payer account or sponsor; leave those keys alone.
                    if (!string.IsNullOrWhiteSpace(payerAccountID))
                        await DbCRUD<TransactionAmountDb>.UpdateAsync(transactionID, context,
                            put: () => new TransactionAmountDb { PayerAccountID = payerAccountID });
                    if (!string.IsNullOrWhiteSpace(sponsorAccountID))
                        await DbCRUD<TransactionAmountDb>.UpdateAsync(transactionID, context,
                            put: () => new TransactionAmountDb { SponsorAccountID = sponsorAccountID });
                }
                else
                {
                    await DbCRUD<TransactionAmountDb>.CreateAsync(dbTransactionAmount, context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentOperation::TrackTransactionAmountAsync", ex, context);
                throw;
            }
        }

        private static string BuildPayoutLookupKey(
            string sponsorAccountID,
            string qrCodeTypeID,
            string transactionID,
            string processor)
        {
            string ownerID = FormatValue.NotEmptyValue(sponsorAccountID)
                ? sponsorAccountID
                : qrCodeTypeID;

            if (FormatValue.EmptyValue(ownerID))
                ownerID = transactionID;

            string resolvedProcessor = FormatValue.NotEmptyValue(processor)
                ? processor
                : ProcessorType.TypeToString(ProcessorType.Type.Stripe);

            return $"{ownerID.Trim()}#{resolvedProcessor.Trim().ToUpperInvariant()}";
        }

        public static async Task<string> GenerateTransactionNumberAsync(
            string id,
            ILambdaContext context,
            int numberLength = 12)
        {
            string number = DefaultValue.EMPTY_STRING;

            NumberToID numberToID = await DataOperation.GetNumberFromIDAsync(id, context);
            if (FormatValue.IsNull(numberToID))
            {
                number = await DataOperation.GenerateUniqueNumberAsync(
                    "TXN",
                    id,
                    IDType.TypeToString(IDType.Type.Transaction),
                    context,
                    numberLength);
            }
            else
            {
                number = numberToID.Number;
            }

            return number;
        }

        public static async Task<List<TransactionAmount>> GetTransactionPaymentsBySourceIDAsync(
            string sourceID,
            ILambdaContext context)
        {
            List<TransactionAmount> paymentTransactions = new List<TransactionAmount>();

            try
            {
                if (FormatValue.EmptyValue(sourceID))
                    return paymentTransactions;

                var attrValues = new Dictionary<string, AttributeValue>
                {
                    [":v_SourceID"] = new AttributeValue(sourceID)
                };

                QueryRequest request = new QueryRequest()
                {
                    TableName = "TransactionAmount",
                    IndexName = "SourceID-index",
                    KeyConditionExpression = "SourceID = :v_SourceID",
                    ExpressionAttributeValues = attrValues,
                };

                IAsyncEnumerable<TransactionAmountDb> transactionDbs = DbCRUD<TransactionAmountDb>.QueryAsync(request, context);
                if (FormatValue.NotNull(transactionDbs))
                {
                    await foreach (TransactionAmountDb transactionDb in transactionDbs)
                    {
                        paymentTransactions.Add(new TransactionAmount()
                        {
                            Amount = transactionDb.Amount,
                            CreateDate = transactionDb.CreateDate,
                            PayerAccountID = transactionDb.PayerAccountID,
                            PayerEmail = transactionDb.PayerEmail,
                            Source = transactionDb.Source,
                            SourceID = transactionDb.SourceID,
                            SponsorAccountID = transactionDb.SponsorAccountID,
                            TransactionID = transactionDb.TransactionID
                        });
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentOperation::GetTransactionPaymentsBySourceIDAsync", ex, context);
                throw;
            }

            return paymentTransactions;
        }

        public static async Task<List<string>> GetPayerEmailsBySourceIDAsync(string sourceID, ILambdaContext context)
        {
            List<string> emails = new List<string>();

            List<TransactionAmount> paymentTransactions = await GetTransactionPaymentsBySourceIDAsync(sourceID, context);
            if (FormatValue.NotNull(paymentTransactions))
            {
                foreach (TransactionAmount transaction in paymentTransactions)
                {
                    if (FormatValue.NotEmptyValue(transaction.PayerEmail))
                    {
                        emails.Add(transaction.PayerEmail);
                    }
                }
            }

            return emails.Distinct().ToList();
        }

        public static async Task<SchedulePaymentTransaction> SchedulePaymentTransactionFromDbAsync(
            SchedulePaymentTransactionDb dbItem,
            ILambdaContext context)
        {
            await Task.CompletedTask;

            if (FormatValue.IsNull(dbItem))
                return null;

            return new SchedulePaymentTransaction()
            {
                Amount = dbItem.Amount,
                AppName = dbItem.AppName,
                CreditAmountApplied = dbItem.CreditAmountApplied,
                DueDate = dbItem.DueDate,
                EmailLink = dbItem.EmailLink,
                FromSchedulePaymentTransactionID = dbItem.FromSchedulePaymentTransactionID,
                PayerAccountID = dbItem.PayerAccountID,
                PayerCoverAmount = dbItem.PayerCoverAmount,
                PaymentSourceID = dbItem.PaymentSourceID,
                PaymentSourceName = dbItem.PaymentSourceName,
                PaymentSourceType = dbItem.PaymentSourceType,
                RequireAction = dbItem.RequireAction,
                RequireActionReason = dbItem.RequireActionReason,
                SchedulePaymentID = dbItem.SchedulePaymentID,
                SchedulePaymentTransactionID = dbItem.SchedulePaymentTransactionID,
                StatusReason = dbItem.StatusReason,
                StatusState = dbItem.StatusState,
                TransactionID = dbItem.TransactionID,
                xReference = dbItem.xReference,
                Runway = dbItem.Runway,
                ScheduleType = dbItem.ScheduleType,
                PayeeAccountID = dbItem.PayeeAccountID,
                TipAmount = dbItem.TipAmount,
                TargetSourceID = dbItem.TargetSourceID,
                TargetSourceName = dbItem.TargetSourceName,
                TargetSourceType = dbItem.TargetSourceType,
                ScheduleDueDate = dbItem.ScheduleDueDate,
                ProcessedDate = dbItem.ProcessedDate,
                PreviousDueDate = dbItem.PreviousDueDate,
                AttemptCount = dbItem.AttemptCount,
                LastAttemptDate = dbItem.LastAttemptDate,
                IdempotencyKey = dbItem.IdempotencyKey,
                ExternalStatus = dbItem.ExternalStatus,
                FailureCode = dbItem.FailureCode,
                FailureMessage = dbItem.FailureMessage,
                ProcessingCompletedDate = dbItem.ProcessingCompletedDate,
                ProcessingExpireDate = dbItem.ProcessingExpireDate,
                ProcessingLeaseID = dbItem.ProcessingLeaseID,
                ProcessingStartedDate = dbItem.ProcessingStartedDate
            };
        }

        public static async Task<List<SchedulePaymentTransaction>> GetSchedulePaymentTransactionsByStatusAsync(
            string statusState,
            ILambdaContext context)
        {
            List<SchedulePaymentTransaction> paymentTransactions = new List<SchedulePaymentTransaction>();

            try
            {
                if (FormatValue.EmptyValue(statusState))
                    return paymentTransactions;

                var attrValues = new Dictionary<string, AttributeValue>
                {
                    [":v_StatusState"] = new AttributeValue(statusState)
                };

                QueryRequest request = new QueryRequest()
                {
                    TableName = "SchedulePaymentTransaction",
                    IndexName = "StatusState-index",
                    KeyConditionExpression = "StatusState = :v_StatusState",
                    ExpressionAttributeValues = attrValues
                };

                IAsyncEnumerable<SchedulePaymentTransactionDb> transactionDbs = DbCRUD<SchedulePaymentTransactionDb>.QueryAsync(request, context);
                if (FormatValue.NotNull(transactionDbs))
                {
                    await foreach (SchedulePaymentTransactionDb transactionDb in transactionDbs)
                    {
                        SchedulePaymentTransaction mapped = await SchedulePaymentTransactionFromDbAsync(transactionDb, context);
                        if (FormatValue.NotNull(mapped))
                        {
                            paymentTransactions.Add(mapped);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentOperation::GetSchedulePaymentTransactionsByStatusAsync", ex, context);
                throw;
            }
            return paymentTransactions;
        }

        public static async Task<List<SchedulePaymentTransaction>> GetSchedulePaymentTransactionsByPayerAccountIDAsync(
            string payerAccountID,
            ILambdaContext context)
        {
            List<SchedulePaymentTransaction> paymentTransactions = new List<SchedulePaymentTransaction>();

            try
            {
                if (FormatValue.EmptyValue(payerAccountID))
                    return paymentTransactions;

                var attrValues = new Dictionary<string, AttributeValue>
                {
                    [":v_PayerAccountID"] = new AttributeValue(payerAccountID)
                };


                QueryRequest request = new QueryRequest()
                {
                    TableName = "SchedulePaymentTransaction",
                    IndexName = "PayerAccountID-index",
                    KeyConditionExpression = "PayerAccountID = :v_PayerAccountID",
                    ExpressionAttributeValues = attrValues
                };

                IAsyncEnumerable<SchedulePaymentTransactionDb> transactionDbs = DbCRUD<SchedulePaymentTransactionDb>.QueryAsync(request, context);
                if (FormatValue.NotNull(transactionDbs))
                {
                    await foreach (SchedulePaymentTransactionDb transactionDb in transactionDbs)
                    {
                        SchedulePaymentTransaction mapped = await SchedulePaymentTransactionFromDbAsync(transactionDb, context);
                        if (FormatValue.NotNull(mapped))
                        {
                            paymentTransactions.Add(mapped);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentOperation::GetSchedulePaymentTransactionsByStatusAsync", ex, context);
                throw;
            }
            return paymentTransactions;
        }

        public static async Task<List<SchedulePaymentTransaction>> GetSchedulePaymentTransactionsByTransactionIDAsync(
            string transactionID,
            ILambdaContext context)
        {
            List<SchedulePaymentTransaction> paymentTransactions = new List<SchedulePaymentTransaction>();

            try
            {
                if (FormatValue.EmptyValue(transactionID))
                    return paymentTransactions;

                var attrValues = new Dictionary<string, AttributeValue>
                {
                    [":v_TransactionID"] = new AttributeValue(transactionID)
                };


                QueryRequest request = new QueryRequest()
                {
                    TableName = "SchedulePaymentTransaction",
                    IndexName = "TransactionID-index",
                    KeyConditionExpression = "TransactionID = :v_TransactionID",
                    ExpressionAttributeValues = attrValues
                };

                IAsyncEnumerable<SchedulePaymentTransactionDb> transactionDbs = DbCRUD<SchedulePaymentTransactionDb>.QueryAsync(request, context);
                if (FormatValue.NotNull(transactionDbs))
                {
                    await foreach (SchedulePaymentTransactionDb transactionDb in transactionDbs)
                    {
                        SchedulePaymentTransaction mapped = await SchedulePaymentTransactionFromDbAsync(transactionDb, context);
                        if (FormatValue.NotNull(mapped))
                        {
                            paymentTransactions.Add(mapped);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentOperation::GetSchedulePaymentTransactionsByTransactionIDAsync", ex, context);
                throw;
            }
            return paymentTransactions;
        }

        public static async Task<ApplicationFee> GetApplicationFeeAsync(
            string organizationID,
            string processor,
            string method,
            string cardBrand,
            string channel,
            decimal donationAmount,
            ILambdaContext context,
            bool isInternationalCard = false)
        {
            ApplicationFee applicationFee = null;

            try
            {
                if (FormatValue.EmptyValue(channel))
                    return null;

                ProcessorFee processorFee = ProcessorOperation.GetProcessorFee(processor, context);
                if (FormatValue.IsNull(processorFee))
                    return null;

                applicationFee = new ApplicationFee()
                {
                    Processor = processor,
                    Method = method,
                    CardBrand = isInternationalCard
                        ? $"{cardBrand}-{CardBrand.BrandToString(CardBrand.Brand.Intl)}"
                        : cardBrand
                };

                ProcessingFee processingFee = null;

                if (PaymentMethods.StringToMethod(method) == PaymentMethods.Method.Ach)
                {
                    processingFee = ProcessorOperation.GetAchProcessingFee(processor, donationAmount, context);
                }
                else if (PaymentMethods.StringToMethod(method) == PaymentMethods.Method.ChargeCard)
                {
                    processingFee = ProcessorOperation.GetCardProcessingFee(processor, cardBrand, donationAmount, context, isInternationalCard);
                }
                else if (PaymentMethods.StringToMethod(method) == PaymentMethods.Method.Crypto)
                {
                    processingFee = ProcessorOperation.GetCryptoProcessingFee(processor, donationAmount, context);
                }
                else if (PaymentMethods.StringToMethod(method) == PaymentMethods.Method.Venmo)
                {
                    processingFee = ProcessorOperation.GetVenmoProcessingFee(processor, donationAmount, context);
                }
                else if (PaymentMethods.StringToMethod(method) == PaymentMethods.Method.PayPal)
                {
                    processingFee = ProcessorOperation.GetPayPalProcessingFee(processor, donationAmount, context);
                }
                else if (PaymentMethods.StringToMethod(method) == PaymentMethods.Method.PayPalCommercePayPal
                    || PaymentMethods.StringToMethod(method) == PaymentMethods.Method.PayPalCommerceVenmo)
                {
                    processingFee = ProcessorOperation.GetPayPalCommerceProcessingFee(processor, method, donationAmount, context);
                }
                else
                {
                    throw ResponseStatusFactory.Failed($"Payment method - {method} is not supported!");
                }

                if (FormatValue.IsNull(processingFee))
                    return applicationFee;

                applicationFee.ProcessorFeeStructure = processingFee.FeeStructure;
                applicationFee.ProcessorFee = processingFee.FeeAmount;
                applicationFee.Message = processingFee.Message;
                applicationFee.Method = processingFee.Method;
                applicationFee.Note = processingFee.Note;

                // Event sponsorships use the existing ticket fee schedule.
                string feeChannel = channel == "sponsorship_package" ? "ticket" : channel;
                FeeStructure channelFeeStructure = await SubscriptionOperation.GetChannelFeeAsync(organizationID, feeChannel, context);
                if (FormatValue.NotNull(channelFeeStructure))
                {
                    decimal channelFee = channelFeeStructure.GetFee(donationAmount);
                    decimal channelMarkupFee = channelFeeStructure.GetMarkupFee(donationAmount);

                    applicationFee.PlatformFeeStructure = channelFeeStructure;
                    applicationFee.PlatformFee = channelFee;
                    applicationFee.FeeAmount = processingFee.FeeAmount + channelFee;
                    applicationFee.MarkupFeeAmount = processingFee.FeeAmount + channelMarkupFee;

                    var benefit = await ScanPay.PromoCode.Model.PromoCodeBenefitService.For(context)
                        .BestBenefitAsync(organizationID, GetAlias(context), channelFee, DateTime.UtcNow);
                    ScanPay.PromoCode.Model.PromoCodeBenefitRules.ApplyToFee(applicationFee, benefit, DateTime.UtcNow);
                }
                else
                {
                    applicationFee.PlatformFeeStructure = null;
                    applicationFee.PlatformFee = 0;
                    applicationFee.FeeAmount = processingFee.FeeAmount;
                    applicationFee.MarkupFeeAmount = processingFee.FeeAmount;
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentOperation::GetApplicationFeeAsync", ex, context);
                throw;
            }

            return applicationFee;
        }

        public static ApplicationFee GetApplicationFeeWithTipping(
            string organizationID,
            string processor,
            string method,
            string cardBrand,
            decimal donationAmount,
            decimal tipAmount,
            ILambdaContext context,
            bool isInternationalCard = false)
        {
            ApplicationFee applicationFee = null;

            try
            {
                ProcessorFee processorFee = ProcessorOperation.GetProcessorFee(processor, context);
                if (FormatValue.IsNull(processorFee))
                    return null;

                applicationFee = new ApplicationFee()
                {
                    Processor = processor,
                    Method = method,
                    CardBrand = cardBrand,
                };

                ProcessingFee processingFee = null;

                if (PaymentMethods.StringToMethod(method) == PaymentMethods.Method.Ach)
                {
                    processingFee = ProcessorOperation.GetAchProcessingFee(processor, donationAmount, context);
                }
                else if (PaymentMethods.StringToMethod(method) == PaymentMethods.Method.ChargeCard)
                {
                    processingFee = ProcessorOperation.GetCardProcessingFee(processor, cardBrand, donationAmount, context, isInternationalCard);
                }
                else if (PaymentMethods.StringToMethod(method) == PaymentMethods.Method.Crypto)
                {
                    processingFee = ProcessorOperation.GetCryptoProcessingFee(processor, donationAmount, context);
                }
                else if (PaymentMethods.StringToMethod(method) == PaymentMethods.Method.Venmo)
                {
                    processingFee = ProcessorOperation.GetVenmoProcessingFee(processor, donationAmount, context);
                }
                else if (PaymentMethods.StringToMethod(method) == PaymentMethods.Method.PayPal)
                {
                    processingFee = ProcessorOperation.GetPayPalProcessingFee(processor, donationAmount, context);
                }
                else
                {
                    throw ResponseStatusFactory.Failed($"Payment method - {method} is not supported!");
                }

                if (FormatValue.IsNull(processingFee))
                    return applicationFee;

                applicationFee.ProcessorFeeStructure = processingFee.FeeStructure;
                applicationFee.ProcessorFee = processingFee.FeeAmount;
                applicationFee.Message = processingFee.Message;
                applicationFee.Method = processingFee.Method;
                applicationFee.TipAmount = tipAmount;
                applicationFee.FeeAmount = processingFee.FeeAmount + tipAmount;
                applicationFee.Note = processingFee.Note;
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentOperation::GetApplicationFeeWithTipping", ex, context);
                throw;
            }
            return applicationFee;
        }

        public static async Task NotifyAccountCreatedAsync(
            string email,
            string username,
            string tempPassword,
            ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(email))
                {
                    string signinUrl = RunwayType.StringToType(GetAlias(context)) == RunwayType.Type.Prod
                        ? "https://gogiveanywhere.com/login"
                        : "https://stage.gogiveanywhere.com/login";

                    Dictionary<string, object> htblTokens = new Dictionary<string, object>()
                    {
                        { ContentToken.TypeToToken(ContentToken.Type.SigninUrl), signinUrl },
                        { ContentToken.TypeToToken(ContentToken.Type.Date), FormatValue.Date(DefaultValue.UtcNow()) },
                        { ContentToken.TypeToToken(ContentToken.Type.Username), email },
                        { ContentToken.TypeToToken(ContentToken.Type.TemporaryPassword), tempPassword },
                        { ContentToken.TypeToToken(ContentToken.Type.Organization), await OrganizationOperation.GetOrganizationDisplayNameAsync(AppConfigSettings.MASTER_ACCOUNT_ID, context) },
                        { ContentToken.TypeToToken(ContentToken.Type.OrganizationLogoImageUrl), await OrganizationOperation.GetOrganizationLogoUrlAsync(AppConfigSettings.MASTER_ACCOUNT_ID, context) },
                    };

                    MessageContent emailContent = new MessageContent()
                    {
                        Subject = "Thank you for signing up to give!",
                        TemplateName = MessageTemplate.NameToString(MessageTemplate.Name.GivingSignup),
                        TokenKeyValues = htblTokens
                    };

                    await NotificationOperation.SendEmailAsync(
                        FromEmail.NameToString(FromEmail.Name.ThankyouDonate),
                        email,
                        emailContent,
                        null,
                        true,
                        context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentOperation::NotifyAccountCreatedAsync", ex, context);
                throw;
            }
        }

        public static async Task<string> CreateUserAccountAsync(string email, ILambdaContext context)
        {
            string payerAccountID = DefaultValue.EMPTY_STRING;

            try
            {
                if (FormatValue.NotEmptyValue(email))
                {
                    string username = email;
                    string tempPassword = $"P@ss1{FormatValue.GenerateAlphaNumericCode(4)}";

                    payerAccountID = await AccountOperation.CreateUserAsync(email, username, tempPassword, context);

                    if (FormatValue.NotEmptyValue(payerAccountID))
                    {
                        await NotifyAccountCreatedAsync(email, username, tempPassword, context);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentOperation::CreateUserAccountAsync", ex, context);
                throw;
            }
            return payerAccountID;
        }

        public static async Task UpdateSchedulePaymentTransactionStatusAsync(
            string schedulePaymentTransactionID,
            string status,
            string reason,
            ILambdaContext context)
        {
            try
            {
                if (FormatValue.EmptyValue(schedulePaymentTransactionID))
                    return;

                SchedulePaymentTransactionDb dbPayment =
                    await DbCRUD<SchedulePaymentTransactionDb>.ReadAsync(schedulePaymentTransactionID, context);

                if (FormatValue.NotNull(dbPayment))
                {
                    await DbCRUD<SchedulePaymentTransactionDb>.UpdateAsync(schedulePaymentTransactionID, context, put: () =>
                        new SchedulePaymentTransactionDb
                        {
                            StatusState = status,
                            StatusReason = reason,
                            LastUpdate = DefaultValue.UtcNow()
                        });
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentOperation::UpdateSchedulePaymentTransactionStatusAsync", ex, context);
                throw;
            }
        }

        public static async Task<List<TransactionAmount>> GetSponsoredTransactionsAsync(
            string sponsoredAccountID,
            ILambdaContext context)
        {
            List<TransactionAmount> sponsoredTransactions = new List<TransactionAmount>();
            try
            {

                var attrValues = new Dictionary<string, AttributeValue>
                {
                    [":v_SponsorAccountID"] = new AttributeValue(sponsoredAccountID)
                };

                QueryRequest request = new QueryRequest()
                {
                    TableName = "TransactionAmount",
                    IndexName = "SponsorAccountID-index",
                    KeyConditionExpression = "SponsorAccountID = :v_SponsorAccountID",
                    ExpressionAttributeValues = attrValues
                };

                IAsyncEnumerable<TransactionAmountDb> transactionDbs = DbCRUD<TransactionAmountDb>.QueryAsync(request, context);
                if (FormatValue.NotNull(transactionDbs))
                {
                    await foreach (TransactionAmountDb transactionDb in transactionDbs)
                    {
                        TransactionAmount mapped = new TransactionAmount()
                        {
                            Amount = transactionDb.Amount,
                            CampaignName = transactionDb.Campaign,
                            CreateDate = transactionDb.CreateDate,
                            GivingRecord = transactionDb.GivingRecord,
                            OnetimePayRequest = transactionDb.OnetimePayRequestJson,
                            PayeeAccountID = transactionDb.PayeeAccountID,
                            PayeeAccountName = transactionDb.PayeeAccountName,
                            PayerAccountID = transactionDb.PayerAccountID,
                            PayerEmail = transactionDb.PayerEmail,
                            Processor = transactionDb.Processor,
                            Source = transactionDb.Source,
                            SourceID = transactionDb.SourceID,
                            SponsorAccountID = transactionDb.SponsorAccountID,
                            TransactionID = transactionDb.TransactionID,
                            TransactionNumber = transactionDb.TransactionNumber
                        };

                        sponsoredTransactions.Add(mapped);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentOperation::GetSponsoredTransactionsAsync", ex, context);
                throw;
            }

            return sponsoredTransactions;
        }
    }
}
