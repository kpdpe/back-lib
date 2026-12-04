using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Amazon.Lambda.Model;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;
using ApplicationSettings = ScanPay.DataModel.Model.ApplicationSettings;

namespace ScanPay.Processor.Model
{
    public class ProcessorOperation : BaseLambdaClass
    {
        public static ProcessorFee GetProcessorFee(string processor, ILambdaContext context)
        {
            ProcessorFee processorFee = null;

            try
            {
                if (FormatValue.NotEmptyValue(processor))
                {
                    ApplicationSettings applicationSettings = AppConfigSettings.GetApplicationSettings(context);
                    if (FormatValue.NotNull(applicationSettings))
                    {
                        if (FormatValue.NotNull(applicationSettings.ProcessorFees))
                        {
                            processorFee = applicationSettings.ProcessorFees.GetValueOrDefault<string, ProcessorFee>(processor, null);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ConfigSettingsOperation::GetProcessorFee", ex, context);
                throw;
            }
            return processorFee;
        }

        public static FeeStructure GetFeeStructure(string processor, string method, ILambdaContext context)
        {
            FeeStructure feeStructure = null;
            try
            {
                ApplicationSettings applicationSettings = AppConfigSettings.GetApplicationSettings(context);
                if (FormatValue.NotNull(applicationSettings))
                {
                    if (FormatValue.NotNull(applicationSettings.ProcessorFees))
                    {
                        if (applicationSettings.ProcessorFees.ContainsKey(processor))
                        {
                            // fee structures for the processor
                            ProcessorFee processorFee = applicationSettings.ProcessorFees[processor];
                            if (FormatValue.NotNull(processorFee))
                            {
                                Dictionary<string, FeeStructure> matrix = processorFee.Fees;
                                if (FormatValue.NotNull(matrix) && matrix.Count > 0)
                                {
                                    if (matrix.TryGetValue(method, out var methodFeeStructure))
                                    {
                                        feeStructure = methodFeeStructure;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ConfigSettingsOperation::GetFeeStructure", ex, context);
                throw;
            }

            if (FormatValue.IsNull(feeStructure))
            {
                throw ResponseStatusFactory.Failed($"Fee structure not found for processor {processor} and method {method}.");
            }

            return feeStructure;
        }

        protected static ProcessingFee GetProcessingFee(string processor, string method, decimal donationAmount, string message, ILambdaContext context)
        {
            ProcessingFee processingFee = null;

            try
            {
                if (FormatValue.NotEmptyValue(processor))
                {
                    FeeStructure feeStructure = GetFeeStructure(processor, method, context);
                    if (FormatValue.NotNull(feeStructure))
                    {
                        decimal feeAmount = feeStructure.GetFee(donationAmount);

                        processingFee = new ProcessingFee()
                        {
                            Processor = processor,
                            Method = method,
                            FeeStructure = feeStructure,
                            FeeAmount = feeAmount,
                            Message = message
                        };
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ConfigSettingsOperation::GetAchProcessingFee", ex, context);
                throw;
            }

            return processingFee;
        }

        public static ProcessingFee GetCardProcessingFee(string processor, string cardBrand, decimal donationAmount, ILambdaContext context, bool isInternationalCard = false)
        {
            ProcessingFee processingFee = null;

            try
            {
                if (FormatValue.NotEmptyValue(processor))
                {
                    string method = PaymentMethods.MethodToString(PaymentMethods.Method.ChargeCard);
                    FeeStructure feeStructure = GetFeeStructure(processor, method, context);
                    string message = $"{processor} card processing fee is {feeStructure.PerTransactionPercent}% + {feeStructure.PerTransactionAmount}.";

                    if (CardBrand.StringToBrand(cardBrand) == CardBrand.Brand.Amex)
                    {
                        // AMEX has higher fee
                        method = $"{PaymentMethods.MethodToString(PaymentMethods.Method.ChargeCard)}-{CardBrand.BrandToString(CardBrand.Brand.Amex)}";
                        feeStructure = GetFeeStructure(processor, method, context);
                        message = $"{processor} processing fee for AMEX card is {feeStructure.PerTransactionPercent}% + {feeStructure.PerTransactionAmount}.";
                    }

                    if (isInternationalCard)
                    {
                        // International card has higher fee
                        method = $"{PaymentMethods.MethodToString(PaymentMethods.Method.ChargeCard)}-{CardBrand.BrandToString(CardBrand.Brand.Intl)}";
                        feeStructure = GetFeeStructure(processor, method, context);
                        message = $"{processor} processing fee for international card is {feeStructure.PerTransactionPercent}% + {feeStructure.PerTransactionAmount}.";
                    }

                    if (isInternationalCard && CardBrand.StringToBrand(cardBrand) == CardBrand.Brand.Amex)
                    {
                        method = $"{PaymentMethods.MethodToString(PaymentMethods.Method.ChargeCard)}-{CardBrand.BrandToString(CardBrand.Brand.Amex)}";
                        feeStructure = GetFeeStructure(processor, method, context);
                        feeStructure.PerTransactionAmount += 1;  // add an additional 1% for international fee
                        message = $"{processor} processing fee for Internation AMEX card is {feeStructure.PerTransactionPercent}% + {feeStructure.PerTransactionAmount}.";
                    }

                    if (FormatValue.NotNull(feeStructure))
                    {
                        decimal feeAmount = feeStructure.GetFee(donationAmount);

                        processingFee = new ProcessingFee()
                        {
                            Processor = processor,
                            Method = method,
                            FeeStructure = feeStructure,
                            FeeAmount = feeAmount,
                            Message = message,
                            Note = $"Additional 1% fee for AMEX and international card."
                        };
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ConfigSettingsOperation::GetCardProcessingFee", ex, context);
                throw;
            }

            return processingFee;
        }

        public static ProcessingFee GetAchProcessingFee(string processor, decimal donationAmount, ILambdaContext context)
        {
            ProcessingFee processingFee = null;

            try
            {
                processingFee = GetProcessingFee(processor, PaymentMethods.MethodToString(PaymentMethods.Method.Ach), donationAmount,
                    $"{processor} processing fee for Ach is {GetFeeStructure(processor, PaymentMethods.MethodToString(PaymentMethods.Method.Ach), context).PerTransactionPercent}% + {GetFeeStructure(processor, PaymentMethods.MethodToString(PaymentMethods.Method.Ach), context).PerTransactionAmount}.",
                    context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ConfigSettingsOperation::GetAchProcessingFee", ex, context);
                throw;
            }

            return processingFee;
        }

        public static ProcessingFee GetCryptoProcessingFee(string processor, decimal donationAmount, ILambdaContext context)
        {
            ProcessingFee processingFee = null;

            try
            {
                processingFee = GetProcessingFee(processor, PaymentMethods.MethodToString(PaymentMethods.Method.Crypto), donationAmount,
                    $"{processor} processing fee for crypto via stablecoin is {GetFeeStructure(processor, PaymentMethods.MethodToString(PaymentMethods.Method.Crypto), context).PerTransactionPercent}% + {GetFeeStructure(processor, PaymentMethods.MethodToString(PaymentMethods.Method.Crypto), context).PerTransactionAmount}.",
                    context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ConfigSettingsOperation::GetCryptoProcessingFee", ex, context);
                throw;
            }
            return processingFee;
        }

        public static ProcessingFee GetVenmoProcessingFee(string processor, decimal donationAmount, ILambdaContext context)
        {
            ProcessingFee processingFee = null;

            try
            {
                processingFee = GetProcessingFee(processor, PaymentMethods.MethodToString(PaymentMethods.Method.Venmo), donationAmount,
                    $"{processor} processing fee for Venmo is {GetFeeStructure(processor, PaymentMethods.MethodToString(PaymentMethods.Method.Venmo), context).PerTransactionPercent}% + {GetFeeStructure(processor, PaymentMethods.MethodToString(PaymentMethods.Method.Venmo), context).PerTransactionAmount}.",
                    context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ConfigSettingsOperation::GetVenmoProcessingFee", ex, context);
                throw;
            }

            return processingFee;
        }

        public static ProcessingFee GetPayPalProcessingFee(string processor, decimal donationAmount, ILambdaContext context)
        {
            ProcessingFee processingFee = null;

            try
            {
                processingFee = GetProcessingFee(processor, PaymentMethods.MethodToString(PaymentMethods.Method.PayPal), donationAmount,
                    $"{processor} processing fee for PayPal is {GetFeeStructure(processor, PaymentMethods.MethodToString(PaymentMethods.Method.PayPal), context).PerTransactionPercent}% + {GetFeeStructure(processor, PaymentMethods.MethodToString(PaymentMethods.Method.PayPal), context).PerTransactionAmount}.",
                    context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ConfigSettingsOperation::GetPayPalProcessingFee", ex, context);
                throw;
            }

            return processingFee;
        }

        public static ProcessingFee GetPayPalCommerceProcessingFee(string processor, string processingMethod, decimal donationAmount, ILambdaContext context)
        {
            ProcessingFee processingFee = null;

            try
            {
                processingFee = GetProcessingFee(processor, processingMethod, donationAmount,
                    $"{processor} processing fee for PayPal is {GetFeeStructure(processor, processingMethod, context).PerTransactionPercent}% + {GetFeeStructure(processor, processingMethod, context).PerTransactionAmount}.",
                    context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ConfigSettingsOperation::GetPayPalCommerceProcessingFee", ex, context);
                throw;
            }

            return processingFee;
        }


        public static async Task<ProcessorAccountInfo> GetCustomOnboardingInfoAsync(string accountID, string accountType, ILambdaContext context)
        {
            ProcessorAccountInfo processorAccountInfo = null;
            try
            {
                if (FormatValue.IsNull(processorAccountInfo))
                {
                    GetProcessorAccountRequest request = new GetProcessorAccountRequest()
                    {
                        AccountID = accountID,
                        AccountType = accountType
                    };

                    InvokeResponse response = await InvokeAsync("scanpay_get_processor_account", JsonConvert.SerializeObject(request), context);
                    if (FormatValue.NotNull(response))
                    {
                        string processorAccountInfoJson = MemoryStreamToString(response.Payload);
                        if (FormatValue.NotEmptyValue(processorAccountInfoJson))
                        {
                            processorAccountInfo = JsonConvert.DeserializeObject<ProcessorAccountInfo>(processorAccountInfoJson);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ProcessorOperation::GetCustomOnboardingInfoAsync", ex, context);
                throw;
            }

            return processorAccountInfo;
        }

        public static async Task RemoveProcessorAccountAsync(string accountID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    RemoveProcessorAccountRequest request = new RemoveProcessorAccountRequest()
                    {
                        AccountID = accountID
                    };

                    InvokeResponse responseImage = await InvokeAsync("scanpay_remove_processor_account", JsonConvert.SerializeObject(request), context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ProcessorOperation::RemoveProcessorAccountAsync", ex, context);
                throw;
            }
        }

        public static async Task<string> CreateProcessAccountAsync(CreateProcessorAccountRequest request, ILambdaContext context)
        {
            string processorAccountID = "";

            try
            {
                InvokeResponse response = await InvokeAsync("scanpay_create_processor_account", JsonConvert.SerializeObject(request), context);
                if (FormatValue.NotNull(response))
                {
                    processorAccountID = MemoryStreamToString(response.Payload);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ProcessorOperation::CreateProcessAccountAsync", ex, context);
                throw;
            }

            return processorAccountID;
        }

        public static async Task<string> GetOnboardingUrlAsync(string accountID, string accountType, ILambdaContext context)
        {
            string url = "";

            try
            {
                GetOnboardingUrlRequest request = new GetOnboardingUrlRequest()
                {
                    AccountID = accountID,
                    AccountType = accountType
                };

                InvokeResponse response = await InvokeAsync("scanpay_get_onboarding_url", JsonConvert.SerializeObject(request), context);
                if (FormatValue.NotNull(response))
                {
                    url = MemoryStreamToString(response.Payload);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ProcessorOperation::GetOnboardingUrlAsync", ex, context);
                throw;
            }

            return url;
        }

        public static async Task<ChargeConnectedAccountResponse> ChargeAccountAsync(ChargeConnectedAccountRequest chargeRequest, ILambdaContext context)
        {
            ChargeConnectedAccountResponse chargeResponse = null;

            try
            {
                InvokeResponse response = await InvokeAsync("scanpay_charge_account", JsonConvert.SerializeObject(chargeRequest), context);
                if (FormatValue.NotNull(response))
                {
                    string payload = MemoryStreamToString(response.Payload);
                    if (FormatValue.NotEmptyValue(payload))
                    {
                        chargeResponse = JsonConvert.DeserializeObject<ChargeConnectedAccountResponse>(payload);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ProcessorOperation::ChargeAccountAsync", ex, context);
                throw;
            }

            return chargeResponse;
        }

        public static async Task<PayoutAccountResponse> PayAccountAsync(PayoutAccountRequest transferRequest, ILambdaContext context)
        {
            PayoutAccountResponse payoutResponse = null;

            try
            {
                InvokeResponse response = await InvokeAsync("scanpay_payout_account", JsonConvert.SerializeObject(transferRequest), context);
                if (FormatValue.NotNull(response))
                {
                    string payload = MemoryStreamToString(response.Payload);
                    if (FormatValue.NotEmptyValue(payload))
                    {
                        payoutResponse = JsonConvert.DeserializeObject<PayoutAccountResponse>(payload);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ProcessorOperation::BankTransferAsync", ex, context);
                throw;
            }

            return payoutResponse;
        }

        public static Dictionary<string, string> GetRunwayProcessorToken(string runwayToken)
        {
            if (FormatValue.EmptyValue(runwayToken))
            {
                runwayToken = "{\"development\":\"\",\"dev\":\"\",\"prod\":\"\",\"sandbox\":\"\"}";
            }

            return JsonConvert.DeserializeObject<Dictionary<string, string>>(runwayToken);
        }

        public static async Task<string> GetAccountProcessorTokenAsync(string accountID, string runway, string defaultProcessorToken, ILambdaContext context)
        {
            string processorAccountToken = defaultProcessorToken;

            if (FormatValue.NotEmptyValue(accountID))
            {
                AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
                if (FormatValue.NotNull(dbAccount))
                {
                    // depricate later - no need for diff runway tokens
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

                        // populate this data field to be use in the future
                        if (FormatValue.EmptyValue(dbAccount.ProcessorToken) && FormatValue.NotEmptyValue(processorAccountToken))
                        {
                            await DbCRUD<AccountDb>.UpdateAsync(accountID, context, put: () => new AccountDb
                            {
                                ProcessorToken = processorAccountToken,
                                LastUpdate = DefaultValue.UtcNow()
                            });
                        }
                    }
                }
            }

            return processorAccountToken;
        }

        public static async Task<string> GetAccountProcessorTokenAsync(string accountID, ILambdaContext context)
        {
            string processorAccountToken = "";

            if (FormatValue.NotEmptyValue(accountID))
            {
                AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
                if (FormatValue.NotNull(dbAccount))
                {
                    if (FormatValue.NotEmptyValue(dbAccount.ProcessorToken))
                    {
                        processorAccountToken = dbAccount.ProcessorToken;
                    }
                    else
                    {
                        // depricate later - no need for diff runway tokens
                        Dictionary<string, string> dictAccountToken = ProcessorOperation.GetRunwayProcessorToken(dbAccount.ProcessorRunwayToken);

                        string runway = GetAlias(context);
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

                            // populate this data field to be use in the future
                            if (FormatValue.EmptyValue(dbAccount.ProcessorToken) && FormatValue.NotEmptyValue(processorAccountToken))
                            {
                                await DbCRUD<AccountDb>.UpdateAsync(accountID, context, put: () => new AccountDb
                                {
                                    ProcessorToken = processorAccountToken,
                                    LastUpdate = DefaultValue.UtcNow()

                                });
                            }
                        }
                    }
                }
            }

            return processorAccountToken;
        }

        public static async Task<string> UpdateAccountProcessorTokenAsync(string accountID, string processorToken, ILambdaContext context)
        {
            string processorAccountToken = "";

            if (FormatValue.NotEmptyValue(accountID))
            {
                AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
                if (FormatValue.NotNull(dbAccount))
                {
                    Dictionary<string, string> dictAccountToken = ProcessorOperation.GetRunwayProcessorToken(dbAccount.ProcessorRunwayToken);
                    string runwayAlias = GetAlias(context);

                    if (dictAccountToken.ContainsKey(runwayAlias))
                    {
                        // update runway
                        dictAccountToken[runwayAlias] = processorToken;
                    }
                    else
                    {
                        // Add - unrecognize runway 
                        dictAccountToken.Add(runwayAlias, processorToken);
                    }

                    // put dictionary back to db
                    await DbCRUD<AccountDb>.UpdateAsync(accountID, context, put: () => new AccountDb
                    {
                        ProcessorRunwayToken = JsonConvert.SerializeObject(dictAccountToken),
                        ProcessorToken = processorToken,
                        LastUpdate = DefaultValue.UtcNow()

                    });
                }
            }

            return processorAccountToken;
        }

        public static async Task<string> ProcessorTokenToAccountAsync(
            string processorToken,
            ILambdaContext context)
        {
            try
            {
                if (FormatValue.EmptyValue(processorToken))
                {
                    Logger.Info(
                        "ProcessorOperation::ProcessorTokenToAccountAsync - processorToken is empty. Skipping Account lookup.",
                        context);

                    return DefaultValue.EMPTY_STRING;
                }

                processorToken = processorToken.Trim();

                var request = new QueryRequest
                {
                    TableName = "Account",
                    IndexName = "ProcessorToken-index",
                    KeyConditionExpression = "ProcessorToken = :v_ProcessorToken",
                    ExpressionAttributeValues = new Dictionary<string, AttributeValue>
                    {
                        [":v_ProcessorToken"] = new AttributeValue
                        {
                            S = processorToken
                        }
                    }
                };

                var accountDbs = DbCRUD<AccountDb>.QueryAsync(request, context);

                if (FormatValue.NotNull(accountDbs))
                {
                    await foreach (AccountDb accountDb in accountDbs)
                    {
                        if (FormatValue.NotNull(accountDb) &&
                            FormatValue.NotEmptyValue(accountDb.AccountID))
                        {
                            return accountDb.AccountID;
                        }
                    }
                }

                return DefaultValue.EMPTY_STRING;
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ProcessorOperation::ProcessorTokenToAccountAsync", ex, context);
                throw;
            }
        }

        public static async Task<string> GetProcessorAsync(string accountID, ILambdaContext context)
        {
            string processor = ProcessorType.TypeToString(ProcessorType.Type.Stripe);

            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    AccountDb dbItem = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
                    if (FormatValue.NotNull(dbItem))
                    {
                        processor = dbItem.Processor;
                    }
                }
            }
            catch (Exception)
            {
            }

            return processor;
        }

        public static Customer CustomerFromDb(CustomerDb dbCustomer, ILambdaContext context)
        {
            Customer customer = null;

            if (FormatValue.NotNull(dbCustomer))
            {
                customer = new Customer()
                {
                    PlatformCustomerID = dbCustomer.PlatformCustomerID,
                    AccountID = dbCustomer.AccountID,
                    Email = dbCustomer.Email,
                    EmailNormalized = dbCustomer.EmailNormalized,
                    FirstName = dbCustomer.FirstName,
                    LastName = dbCustomer.LastName,
                    CreateDate = dbCustomer.CreateDate,
                    LastUpdate = dbCustomer.LastUpdate,
                    StatusState = dbCustomer.StatusState,
                    Runway = dbCustomer.Runway,
                    Metadata = dbCustomer.Metadata,
                };
            }

            return customer;
        }

        public static ProcessorInfo ProcessorInfoFromDb(ProcessorInfoDb dbProcessorInfo, ILambdaContext context)
        {
            ProcessorInfo info = null;

            if (FormatValue.NotNull(dbProcessorInfo))
            {
                info = new ProcessorInfo()
                {
                    AccountID = dbProcessorInfo.AccountID,
                    CreateDate = dbProcessorInfo.CreateDate,
                    CustomerID = dbProcessorInfo.CustomerID,
                    Email = dbProcessorInfo.Email,
                    HolderName = dbProcessorInfo.HolderName,
                    LastUpdate = dbProcessorInfo.LastUpdate,
                    PaymentSourceType = dbProcessorInfo.PaymentSourceType,
                    Processor = dbProcessorInfo.Processor,
                    ProcessorInfoID = dbProcessorInfo.ProcessorInfoID,
                    Runway = dbProcessorInfo.Runway,
                    IdentityType = dbProcessorInfo.IdentityType,
                    LookupKeyID = dbProcessorInfo.LookupKeyID,
                    SetupIntentClientSecret = dbProcessorInfo.SetupIntentClientSecret
                };
            }

            return info;
        }

        public static async Task<List<ProcessorInfo>> GetProcessorInfoListByEmailAsync(string email, ILambdaContext context)
        {
            List<ProcessorInfo> infoList = new List<ProcessorInfo>();
            try
            {
                var attrValues = new Dictionary<string, AttributeValue>();
                attrValues.Add(":v_Email", new AttributeValue(email));

                QueryRequest request = null;
                request = new QueryRequest()
                {
                    TableName = "ProcessorInfo",
                    IndexName = "Email-index",
                    KeyConditionExpression = "Email = :v_Email",
                    ExpressionAttributeValues = attrValues
                };

                IAsyncEnumerable<ProcessorInfoDb> processorInfoDbs = DbCRUD<ProcessorInfoDb>.QueryAsync(request, context);
                if (FormatValue.NotNull(processorInfoDbs))
                {
                    await foreach (ProcessorInfoDb processorInfoDb in processorInfoDbs)
                    {
                        if (FormatValue.IsEqual(processorInfoDb.Runway, GetAlias(context)))
                        {
                            ProcessorInfo info = ProcessorInfoFromDb(processorInfoDb, context);
                            infoList.Add(info);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Processoroperation::GetProcessorInfoListByEmailAsync", ex, context);
                throw;
            }

            return infoList;
        }

        public static async Task<List<ProcessorInfo>> GetProcessorInfoListByAccountIDAsync(string accountID, ILambdaContext context)
        {
            List<ProcessorInfo> infoList = new List<ProcessorInfo>();
            try
            {
                var attrValues = new Dictionary<string, AttributeValue>();
                attrValues.Add(":v_AccountID", new AttributeValue(accountID));

                QueryRequest request = null;
                request = new QueryRequest()
                {
                    TableName = "ProcessorInfo",
                    IndexName = "AccountID-index",
                    KeyConditionExpression = "AccountID = :v_AccountID",
                    ExpressionAttributeValues = attrValues
                };

                IAsyncEnumerable<ProcessorInfoDb> processorInfoDbs = DbCRUD<ProcessorInfoDb>.QueryAsync(request, context);
                if (FormatValue.NotNull(processorInfoDbs))
                {
                    await foreach (ProcessorInfoDb processorInfoDb in processorInfoDbs)
                    {
                        if (FormatValue.IsEqual(processorInfoDb.Runway, GetAlias(context)))
                        {
                            ProcessorInfo info = ProcessorInfoFromDb(processorInfoDb, context);
                            infoList.Add(info);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Processoroperation::GetProcessorInfoListByAccountIDAsync", ex, context);
                throw;
            }

            return infoList;
        }

        public static async Task<ProcessorInfo> GetProcessorInfoByLookupKeyAsync(string lookupKeyId, ILambdaContext context)
        {
            ProcessorInfo info = null;
            try
            {
                if (FormatValue.EmptyValue(lookupKeyId))
                {
                    return null;
                }

                var attrValues = new Dictionary<string, AttributeValue>();
                attrValues.Add(":v_LookupKeyID", new AttributeValue(lookupKeyId));

                QueryRequest request = null;
                request = new QueryRequest()
                {
                    TableName = "ProcessorInfo",
                    IndexName = "LookupKeyID-index",
                    KeyConditionExpression = "LookupKeyID = :v_LookupKeyID",
                    ExpressionAttributeValues = attrValues
                };

                IAsyncEnumerable<ProcessorInfoDb> processorInfoDbs = DbCRUD<ProcessorInfoDb>.QueryAsync(request, context);
                if (FormatValue.NotNull(processorInfoDbs))
                {
                    ProcessorInfoDb infoDb = await processorInfoDbs.FirstOrDefaultAsync<ProcessorInfoDb>();
                    if (FormatValue.NotNull(infoDb))
                    {
                        info = ProcessorOperation.ProcessorInfoFromDb(infoDb, context);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Processoroperation::GetProcessorInfoByLookupKeyAsync", ex, context);
                throw;
            }

            return info;
        }


        private static string NormalizeEmail(string email)
        {
            return string.IsNullOrWhiteSpace(email)
                ? ""
                : email.Trim().ToLowerInvariant();
        }

        private static string BuildProcessorIdentityLookupKey(
            string processor,
            string runway,
            string accountId,
            string normalizedEmail)
        {
            processor = (processor ?? "").Trim().ToLowerInvariant();
            runway = (runway ?? "").Trim().ToLowerInvariant();

            if (!string.IsNullOrWhiteSpace(accountId))
            {
                return $"{processor}|{runway}|account|{accountId.Trim()}";
            }

            if (!string.IsNullOrWhiteSpace(normalizedEmail))
            {
                return $"{processor}|{runway}|guest_email|{normalizedEmail}";
            }

            throw ResponseStatusFactory.BadRequest("Either accountId or email is required.");
        }

        public static string LookupKeyID(string platformCustomerID, string processor, ILambdaContext context)
        {
            return $"{platformCustomerID}-{processor}-{GetAlias(context)}";
        }

        public static async Task<string> GetPlatformCustomerIDAsync(string email, ILambdaContext context)
        {
            const string operation = "ProcessorOperation::GetPlatformCustomerIDAsync";

            try
            {
                if (FormatValue.EmptyValue(email))
                    return string.Empty;

                string normalizedEmail = FormatValue.NormalizeEmail(email);
                if (FormatValue.EmptyValue(normalizedEmail))
                    return string.Empty;

                string runway = GetAlias(context);
                if (FormatValue.EmptyValue(runway))
                    return string.Empty;

                // 1. Try identity row first
                string customerID = await GetPlatformCustomerIDFromIdentityAsync(email, context);
                if (FormatValue.NotEmptyValue(customerID))
                    return customerID;

                // 2. Fall back to existing GSI lookup
                var request = new QueryRequest
                {
                    TableName = "Customer",
                    IndexName = "EmailNormalized-index",
                    KeyConditionExpression = "EmailNormalized = :v_EmailNormalized",
                    ExpressionAttributeValues = new Dictionary<string, AttributeValue>
                    {
                        [":v_EmailNormalized"] = new AttributeValue { S = normalizedEmail }
                    }
                };

                await foreach (CustomerDb customerDb in DbCRUD<CustomerDb>.QueryAsync(request, context))
                {
                    if (customerDb == null)
                        continue;

                    if (FormatValue.NotEqual(customerDb.Runway, runway))
                        continue;

                    if (FormatValue.NotEqual(customerDb.RecordType, "CustomerProfile") && FormatValue.NotEmptyValue(customerDb.RecordType))
                        continue;

                    if (FormatValue.EmptyValue(customerDb.PlatformCustomerID))
                        continue;

                    // 3. Lazy backfill identity row for future safety
                    await TryCreateIdentityRowAsync(
                        email: email,
                        normalizedEmail: normalizedEmail,
                        runway: runway,
                        platformCustomerID: customerDb.PlatformCustomerID,
                        context: context);

                    return customerDb.PlatformCustomerID;
                }

                return string.Empty;
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(operation, ex, context);
                throw;
            }
        }

        private static async Task TryCreateIdentityRowAsync(
            string email,
            string normalizedEmail,
            string runway,
            string platformCustomerID,
            ILambdaContext context)
        {
            const string operation = "ProcessorOperation::TryCreateIdentityRowAsync";

            try
            {
                if (FormatValue.EmptyValue(email) ||
                    FormatValue.EmptyValue(normalizedEmail) ||
                    FormatValue.EmptyValue(runway) ||
                    FormatValue.EmptyValue(platformCustomerID))
                {
                    return;
                }

                string identityPlatformCustomerID = CustomerKeys.BuildIdentityPlatformCustomerID(runway, normalizedEmail);
                string customerIdentityKey = CustomerKeys.BuildCustomerIdentityKey(runway, normalizedEmail);
                string utcNow = DateTime.UtcNow.ToString("o");

                try
                {
                    await new AmazonDynamoDBClient().PutItemAsync(new PutItemRequest
                    {
                        TableName = "Customer",
                        Item = new Dictionary<string, AttributeValue>
                        {
                            ["PlatformCustomerID"] = new AttributeValue { S = identityPlatformCustomerID },
                            ["RecordType"] = new AttributeValue { S = "CustomerIdentity" },
                            ["IdentityPlatformCustomerID"] = new AttributeValue { S = platformCustomerID },
                            ["CustomerIdentityKey"] = new AttributeValue { S = customerIdentityKey },
                            ["Email"] = new AttributeValue { S = email },
                            ["EmailNormalized"] = new AttributeValue { S = normalizedEmail },
                            ["Runway"] = new AttributeValue { S = runway },
                            ["CreateDate"] = new AttributeValue { S = utcNow },
                            ["LastUpdate"] = new AttributeValue { S = utcNow }
                        },
                        ConditionExpression = "attribute_not_exists(PlatformCustomerID)"
                    });
                }
                catch (ConditionalCheckFailedException)
                {
                    // already exists - safe to ignore
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(operation, ex, context);
                throw;
            }
        }

        public static async Task<string> AddProcessInfoAsync(
            ProcessorInfo processorInfo,
            string paymentMethod,
            ILambdaContext context)
        {
            string processorInfoID = "";

            try
            {
                if (FormatValue.IsNull(processorInfo))
                {
                    throw ResponseStatusFactory.BadRequest("ProcessorInfo is required.");
                }

                if (FormatValue.EmptyValue(processorInfo.AccountID))
                {
                    throw ResponseStatusFactory.BadRequest("ProcessorInfo.AccountID is required.");
                }

                string normalizedEmail = FormatValue.NotEmptyValue(processorInfo.Email)
                    ? FormatValue.NormalizeEmail(processorInfo.Email)
                    : "";

                string processorCustomerID = await GetProcessorCustomerIDAsync(
                    processorInfo.Processor,
                    processorInfo.AccountID,
                    normalizedEmail,
                    context);

                if (FormatValue.EmptyValue(processorCustomerID))
                {
                    string platformCustomerID = await GetOrCreatePlatformCustomerAsync(
                        processorInfo.AccountID,
                        normalizedEmail,
                        GetAlias(context),
                        context);

                    if (FormatValue.EmptyValue(platformCustomerID))
                    {
                        throw ResponseStatusFactory.Failed(
                            $"Failed to create a PlatformCustomer - accountID={processorInfo.AccountID} and email={processorInfo.Email}!");
                    }

                    processorInfoID = FormatValue.NewID();

                    ProcessorInfoDb dbProcessorInfo = new ProcessorInfoDb()
                    {
                        ProcessorInfoID = processorInfoID,
                        AccountID = processorInfo.AccountID,
                        HolderName = processorInfo.HolderName,
                        Email = normalizedEmail,
                        CustomerID = processorInfo.CustomerID,
                        Processor = processorInfo.Processor,
                        PaymentSourceType = paymentMethod,
                        Runway = GetAlias(context),
                        LookupKeyID = LookupKeyID(platformCustomerID, processorInfo.Processor, context),
                        PlatformCustomerID = platformCustomerID,
                    };

                    context.Logger.LogInformation(
                        $"INFO: AddProcessInfoAsync write: ProcessorInfoID=[{dbProcessorInfo.ProcessorInfoID}], AccountID=[{dbProcessorInfo.AccountID}], Email=[{dbProcessorInfo.Email}], Processor=[{dbProcessorInfo.Processor}], LookupKeyID=[{dbProcessorInfo.LookupKeyID}], PlatformCustomerID=[{dbProcessorInfo.PlatformCustomerID}]");

                    await DbCRUD<ProcessorInfoDb>.CreateAsync(dbProcessorInfo, context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Processoroperation::AddProcessInfoAsync", ex, context);
                throw;
            }

            return processorInfoID;
        }

        public static async Task UpdateProcessInfoAsync(string accountID, ProcessorInfo processorInfo, string paymentMethod, ILambdaContext context)
        {
            try
            {
                if (FormatValue.IsNull(processorInfo))
                {
                    return;
                }

                string processor = FormatValue.NotEmptyValue(processorInfo.Processor)
                    ? processorInfo.Processor
                    : ProcessorType.TypeToString(ProcessorType.Type.Stripe);

                string runway = GetAlias(context) ?? "";

                string normalizedEmail = FormatValue.NotEmptyValue(processorInfo.Email)
                    ? FormatValue.NormalizeEmail(processorInfo.Email)
                    : "";

                string lookupKey = BuildProcessorIdentityLookupKey(
                    processor,
                    runway,
                    accountID,
                    normalizedEmail);

                ProcessorInfo info = await GetProcessorInfoByLookupKeyAsync(lookupKey, context);
                if (FormatValue.IsNull(info))
                {
                    return;
                }

                await DbCRUD<ProcessorInfoDb>.UpdateAsync(processorInfo.ProcessorInfoID, context, put: () => new ProcessorInfoDb
                {
                    AccountID = FormatValue.NotEmptyValue(processorInfo.AccountID) ? processorInfo.AccountID : info.AccountID,
                    CustomerID = FormatValue.NotEmptyValue(processorInfo.CustomerID) ? processorInfo.CustomerID : info.CustomerID,
                    Email = FormatValue.NotEmptyValue(processorInfo.Email) ? FormatValue.NormalizeEmail(processorInfo.Email) : info.Email,
                    HolderName = FormatValue.NotEmptyValue(processorInfo.HolderName) ? processorInfo.HolderName : info.HolderName,
                    LastUpdate = DefaultValue.UtcNow(),
                    Processor = FormatValue.NotEmptyValue(processorInfo.Processor) ? processorInfo.Processor : info.Processor,
                    Runway = runway,
                    PlatformCustomerID = FormatValue.NotEmptyValue(processorInfo.PlatformCustomerID)
                        ? processorInfo.PlatformCustomerID
                        : info.PlatformCustomerID,
                    LookupKeyID = FormatValue.NotEmptyValue(info.LookupKeyID)
                        ? info.LookupKeyID
                        : lookupKey,
                    IdentityType = FormatValue.NotEmptyValue(info.IdentityType)
                        ? info.IdentityType
                        : (FormatValue.NotEmptyValue(accountID) ? "account" : "guest_email"),
                    PaymentSourceType = FormatValue.NotEmptyValue(processorInfo.PaymentSourceType)
                        ? processorInfo.PaymentSourceType
                        : info.PaymentSourceType,
                    SetupIntentClientSecret = FormatValue.NotEmptyValue(processorInfo.SetupIntentClientSecret)
                        ? processorInfo.SetupIntentClientSecret
                        : info.SetupIntentClientSecret
                });
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Processoroperation::UpdateProcessInfoAsync", ex, context);
                throw;
            }
        }

        public static async Task<string> GetPlatformCustomerIDFromIdentityAsync(
            string email,
            ILambdaContext context)
        {
            const string operation = "Customer::GetPlatformCustomerIDFromIdentityAsync";

            if (FormatValue.EmptyValue(email))
                return string.Empty;

            string normalizedEmail = FormatValue.NormalizeEmail(email);
            if (FormatValue.EmptyValue(normalizedEmail))
                return string.Empty;

            string runway = GetAlias(context);
            if (FormatValue.EmptyValue(runway))
                throw new Exception($"{operation} - runway is required.");

            string identityPlatformCustomerID =
                CustomerKeys.BuildIdentityPlatformCustomerID(runway, normalizedEmail);

            var dynamo = new AmazonDynamoDBClient();

            var response = await dynamo.GetItemAsync(new GetItemRequest
            {
                TableName = "Customer",
                Key = new Dictionary<string, AttributeValue>
                {
                    ["PlatformCustomerID"] = new AttributeValue(identityPlatformCustomerID)
                },
                ConsistentRead = true
            });

            if (response?.Item == null || response.Item.Count == 0)
                return string.Empty;

            if (!response.Item.TryGetValue("IdentityPlatformCustomerID", out var customerIdAttr))
                return string.Empty;

            return customerIdAttr?.S ?? string.Empty;
        }

        public static async Task<string> GetProcessorCustomerIDAsync(
            string processor,
            string accountID,
            string email,
            ILambdaContext context)
        {
            try
            {
                if (FormatValue.EmptyValue(processor))
                {
                    throw ResponseStatusFactory.BadRequest("Processor is required.");
                }

                string normalizedProcessor = processor.Trim();
                string normalizedAccountID = accountID?.Trim() ?? "";
                string normalizedEmail = FormatValue.NormalizeEmail(email);

                context.Logger.LogInformation(
                    $"INFO: GetProcessorCustomerIDAsync: processor=[{normalizedProcessor}], accountID=[{normalizedAccountID}], email=[{normalizedEmail}]");

                // 1. Prefer AccountID lookup
                if (FormatValue.NotEmptyValue(normalizedAccountID))
                {
                    ProcessorInfo existingByAccount = await GetProcessorInfoByAccountIDAsync(
                        normalizedProcessor,
                        normalizedAccountID,
                        context);

                    if (FormatValue.NotNull(existingByAccount) &&
                        FormatValue.NotEmptyValue(existingByAccount.CustomerID))
                    {
                        return existingByAccount.CustomerID;
                    }
                }

                // 2. Optional fallback by email only for legacy rows
                if (FormatValue.NotEmptyValue(normalizedEmail))
                {
                    ProcessorInfo existingByEmail = await GetProcessorInfoByEmailAsync(
                        normalizedProcessor,
                        normalizedEmail,
                        context);

                    if (FormatValue.NotNull(existingByEmail) &&
                        FormatValue.NotEmptyValue(existingByEmail.CustomerID))
                    {
                        return existingByEmail.CustomerID;
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ProcessorOperation::GetProcessorCustomerIDAsync", ex, context);
                throw;
            }

            return "";
        }


        private static string BuildPlatformCustomerLookupKey(string accountId, string normalizedEmail)
        {
            if (FormatValue.NotEmptyValue(accountId))
            {
                return $"account|{accountId.Trim()}";
            }

            if (FormatValue.NotEmptyValue(normalizedEmail))
            {
                return $"guest_email|{normalizedEmail}";
            }

            throw ResponseStatusFactory.BadRequest("Either accountId or email is required.");
        }

        private static string BuildCustomerIdentityKey(string accountId, string normalizedEmail)
        {
            if (!string.IsNullOrWhiteSpace(accountId))
            {
                return $"account|{accountId.Trim()}";
            }

            if (!string.IsNullOrWhiteSpace(normalizedEmail))
            {
                return $"guest_email|{normalizedEmail}";
            }

            throw ResponseStatusFactory.BadRequest("Either accountId or email is required.");
        }

        public static async Task<CustomerDb> GetCustomerByAccountIDSafeAsync(string accountID, ILambdaContext context)
        {
            if (string.IsNullOrWhiteSpace(accountID))
            {
                context.Logger.LogInformation("INFO: GetCustomerByAccountIDSafeAsync skipped because accountID is empty.");
                return null;
            }

            accountID = accountID.Trim();

            return await GetCustomerByAccountIdAsync(accountID, context);
        }


        public static async Task<string> GetOrCreatePlatformCustomerAsync(
            string accountID,
            string email,
            string runway,
            ILambdaContext context)
        {
            if(FormatValue.EmptyValue(email) && FormatValue.NotEmptyValue(accountID))
            {
                AccountDb accountDb = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
                if (FormatValue.NotNull(accountDb))
                {
                    email = accountDb.Email;
                }
            }

            var canonicalAccountID = AccountIdentityResolver.ResolveCanonicalAccountID(accountID, email);
            var normalizedEmail = AccountIdentityResolver.NormalizeEmail(email);

            if (FormatValue.EmptyValue(normalizedEmail))
            {
                throw ResponseStatusFactory.BadRequest("Email is required.");
            }

            var customerIdentityKey = CustomerKeys.BuildCustomerIdentityKey(runway, normalizedEmail);

            context.Logger.LogInformation(
                $"INFO: GetOrCreatePlatformCustomerAsync: runway=[{runway}], accountID=[{canonicalAccountID}], normalizedEmail=[{normalizedEmail}], identityKey=[{customerIdentityKey}]");

            // STEP 1: LOOKUP EXISTING (via GSI)
            var existing = await GetCustomerByCustomerIdentityKeyAsync(customerIdentityKey, context);
            if (FormatValue.NotNull(existing))
            {
                return existing.PlatformCustomerID;
            }

            // STEP 2: CREATE NEW
            var customer = new CustomerDb
            {
                PlatformCustomerID = FormatValue.NewID(),
                AccountID = canonicalAccountID,
                Email = email?.Trim() ?? string.Empty,
                EmailNormalized = normalizedEmail,

                // THIS FIXES YOUR DYNAMO ERROR
                CustomerIdentityKey = customerIdentityKey,

                Runway = runway ?? string.Empty,
                RecordType = "CustomerProfile",
                StatusState = "active",
                CreateDate = DateTime.UtcNow,
                LastUpdate = DateTime.UtcNow
            };

            await DbCRUD<CustomerDb>.CreateAsync(customer, context);

            return customer.PlatformCustomerID;
        }


        public static async Task<CustomerDb> GetCustomerByCustomerIdentityKeyAsync(
            string identityKey,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(identityKey))
            {
                return null;
            }

            CustomerDb dbCustomer = null;

            var attrValues = new Dictionary<string, AttributeValue>();
            attrValues.Add(":v_CustomerIdentityKey", new AttributeValue(identityKey));

            QueryRequest request = null;
            request = new QueryRequest()
            {
                TableName = "Customer",
                IndexName = "CustomerIdentityKey-index",
                KeyConditionExpression = "CustomerIdentityKey = :v_CustomerIdentityKey",
                ExpressionAttributeValues = attrValues
            };

            IAsyncEnumerable<CustomerDb> itemDbs = DbCRUD<CustomerDb>.QueryAsync(request, context);
            if (FormatValue.NotNull(itemDbs))
            {
                dbCustomer = await itemDbs.FirstOrDefaultAsync<CustomerDb>();
            }

            return dbCustomer;
        }

        public static async Task<CustomerDb> GetCustomerByAccountIdAsync(
            string accountId,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(accountId))
            {
                return null;
            }

            CustomerDb dbCustomer = null;

            var attrValues = new Dictionary<string, AttributeValue>();
            attrValues.Add(":v_AccountID", new AttributeValue(accountId));

            QueryRequest request = null;
            request = new QueryRequest()
            {
                TableName = "Customer",
                IndexName = "AccountID-index",
                KeyConditionExpression = "AccountID = :v_AccountID",
                ExpressionAttributeValues = attrValues
            };

            IAsyncEnumerable<CustomerDb> itemDbs = DbCRUD<CustomerDb>.QueryAsync(request, context);
            if (FormatValue.NotNull(itemDbs))
            {
                dbCustomer = await itemDbs.FirstOrDefaultAsync<CustomerDb>();
            }

            return dbCustomer;
        }

        public static async Task<CustomerDb> GetCustomerByEmailAsync(
            string normalizedEmail,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(normalizedEmail))
            {
                return null;
            }

            CustomerDb dbCustomer = null;

            var attrValues = new Dictionary<string, AttributeValue>();
            attrValues.Add(":v_EmailNormalized", new AttributeValue(normalizedEmail));

            QueryRequest request = null;
            request = new QueryRequest()
            {
                TableName = "Customer",
                IndexName = "EmailNormalized-index",
                KeyConditionExpression = "EmailNormalized = :v_EmailNormalized",
                ExpressionAttributeValues = attrValues
            };

            IAsyncEnumerable<CustomerDb> itemDbs = DbCRUD<CustomerDb>.QueryAsync(request, context);
            if (FormatValue.NotNull(itemDbs))
            {
                dbCustomer = await itemDbs.FirstOrDefaultAsync<CustomerDb>();
            }

            return dbCustomer;
        }

        public static async Task<ProcessorInfo> GetProcessorInfoForAccountAsync(
            string accountID,
            string paymentMethod,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(accountID))
            {
                return null;
            }

            string processor = ProcessorType.TypeToString(ProcessorType.Type.Stripe);
            string runway = GetAlias(context) ?? "";

            string lookupKey = $"{processor.ToLowerInvariant()}|{runway.ToLowerInvariant()}|account|{accountID.Trim()}";

            lookupKey = BuildProcessorIdentityLookupKey(processor, runway, accountID, "");
            return await GetProcessorInfoByLookupKeyAsync(lookupKey, context);
        }

        public static async Task ReconcileStripeCustomerForAccountAsync(
            string accountID,
            string stripeCustomerID,
            string email,
            string paymentMethod,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(accountID) || FormatValue.EmptyValue(stripeCustomerID))
            {
                return;
            }

            string normalizedEmail = FormatValue.NotEmptyValue(email)
                ? FormatValue.NormalizeEmail(email)
                : $"NOEMAIL@{accountID}";

            string processor = ProcessorType.TypeToString(ProcessorType.Type.Stripe);
            string runway = GetAlias(context) ?? "";
            string lookupKey = $"{processor}|{runway}|account|{accountID}";

            ProcessorInfo existing = await GetProcessorInfoByLookupKeyAsync(lookupKey, context);

            if (FormatValue.NotNull(existing))
            {
                if (!FormatValue.IsEqual(existing.CustomerID, stripeCustomerID) ||
                    !FormatValue.IsEqual(existing.Email, normalizedEmail))
                {
                    await DbCRUD<ProcessorInfoDb>.UpdateAsync(existing.ProcessorInfoID, context, put: () => new ProcessorInfoDb
                    {
                        CustomerID = stripeCustomerID,
                        Email = normalizedEmail,
                        LastUpdate = DefaultValue.UtcNow(),
                        PaymentSourceType = FormatValue.NotEmptyValue(paymentMethod)
                            ? paymentMethod
                            : existing.PaymentSourceType
                    });
                }

                return;
            }

            var db = new ProcessorInfoDb
            {
                ProcessorInfoID = FormatValue.NewID(),
                AccountID = accountID,
                CustomerID = stripeCustomerID,
                Email = normalizedEmail,
                HolderName = "",
                Processor = processor,
                PaymentSourceType = paymentMethod,
                Runway = runway,
                LookupKeyID = lookupKey,
                PlatformCustomerID = "",
                IdentityType = "account",
                CreateDate = DefaultValue.UtcNow(),
                LastUpdate = DefaultValue.UtcNow(),
                SetupIntentClientSecret = ""
            };

            await DbCRUD<ProcessorInfoDb>.CreateAsync(db, context);
        }

        public async Task AddProcessInfoAsync(
            ProcessorInfo processorInfo,
            string paymentMethod,
            string runway,
            ILambdaContext context)
        {
            if (processorInfo == null)
            {
                throw ResponseStatusFactory.BadRequest("ProcessorInfo is required.");
            }

            processorInfo.AccountID = string.IsNullOrWhiteSpace(processorInfo.AccountID)
                ? AccountIdentityResolver.ResolveCanonicalAccountID(processorInfo.AccountID, processorInfo.Email)
                : processorInfo.AccountID.Trim();

            if (string.IsNullOrWhiteSpace(processorInfo.AccountID))
            {
                throw ResponseStatusFactory.BadRequest("ProcessorInfo.AccountID is required.");
            }

            processorInfo.Email = processorInfo.Email?.Trim() ?? string.Empty;
            processorInfo.LookupKeyID = string.IsNullOrWhiteSpace(processorInfo.LookupKeyID)
                ? $"stripe|{runway}|{processorInfo.AccountID}"
                : processorInfo.LookupKeyID;

            context.Logger.LogInformation(
                $"INFO: AddProcessInfoAsync write: runway=[{runway}], ProcessorInfoID=[{processorInfo.ProcessorInfoID}], AccountID=[{processorInfo.AccountID}], Email=[{processorInfo.Email}], LookupKeyID=[{processorInfo.LookupKeyID}]");

            ProcessorInfoDb dbProcessorInfo = new ProcessorInfoDb()
            {
                AccountID = processorInfo.AccountID,
                Email = processorInfo.Email,
                CreateDate = DateTime.UtcNow,
                CustomerID = processorInfo.CustomerID,
                HolderName = processorInfo.HolderName,
                IdentityType = processorInfo.IdentityType,
                LastUpdate = DateTime.UtcNow,
                LookupKeyID = processorInfo.LookupKeyID,
                PaymentSourceType = processorInfo.PaymentSourceType,
                PlatformCustomerID = processorInfo.PlatformCustomerID,
                Processor = processorInfo.Processor,
                ProcessorInfoID = processorInfo.ProcessorInfoID,
                Runway = processorInfo.Runway,
                SetupIntentClientSecret = processorInfo.SetupIntentClientSecret
            };

            await DbCRUD<ProcessorInfoDb>.CreateAsync(dbProcessorInfo, context);
        }
        public static async Task<CustomerDb> GetCustomerByEmailNormalizedSafeAsync(
            string normalizedEmail,
            ILambdaContext context)
        {
            if (string.IsNullOrWhiteSpace(normalizedEmail))
            {
                context.Logger.LogInformation("INFO: GetCustomerByEmailNormalizedSafeAsync skipped because email is empty.");
                return null;
            }

            normalizedEmail = normalizedEmail.Trim().ToLowerInvariant();

            try
            {
                return await GetCustomerByEmailAsync(normalizedEmail, context);
            }
            catch (Exception ex)
            {
                context.Logger.LogError($"ERROR: GetCustomerByEmailNormalizedSafeAsync failed: {ex}");
                throw;
            }
        }

        public static async Task<ProcessorInfo> GetProcessorInfoByAccountIDAsync(
            string processor,
            string accountID,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(accountID))
            {
                return null;
            }

            List<ProcessorInfo> processorInfos = await GetProcessorInfoListByAccountIDAsync(accountID, context);
            if (processorInfos.Count == 0)
            {
                return null;
            }

            foreach (var item in processorInfos)
            {
                if (string.Equals(item.Processor, processor, StringComparison.OrdinalIgnoreCase))
                {
                    return item;
                }
            }

            return null;
        }

        public static async Task<ProcessorInfo> GetProcessorInfoByEmailAsync(
            string processor,
            string normalizedEmail,
            ILambdaContext context)
        {
            if (FormatValue.EmptyValue(normalizedEmail))
            {
                return null;
            }

            List<ProcessorInfo> processorInfos = await GetProcessorInfoListByEmailAsync(normalizedEmail, context);
            if (processorInfos.Count == 0)
            {
                return null;
            }

            foreach (var item in processorInfos)
            {
                if (string.Equals(item.Processor, processor, StringComparison.OrdinalIgnoreCase))
                {
                    return item;
                }
            }

            return null;
        }

        public static async Task<CancelAchPaymentResponse> CancelPaymentAsync(
            CancelPaymentRequest cancelRequest,
            ILambdaContext context)
        {
            CancelAchPaymentResponse cancelResponse = null;

            try
            {
                if (FormatValue.IsNull(cancelRequest))
                    throw ResponseStatusException.ResponseStatusFactory.BadRequest(
                        "Cancel payment request is required.");

                InvokeResponse response =
                    await InvokeAsync(
                        "scanpay_cancel_payment",
                        JsonConvert.SerializeObject(cancelRequest),
                        context);

                if (FormatValue.NotNull(response))
                {
                    string payload =
                        MemoryStreamToString(response.Payload);

                    if (FormatValue.NotEmptyValue(payload))
                    {
                        cancelResponse =
                            JsonConvert.DeserializeObject<CancelAchPaymentResponse>(
                                payload);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(
                    "ProcessorOperation::CancelPaymentAsync",
                    ex,
                    context);

                throw;
            }

            return cancelResponse;
        }

        public static async Task<RefundPaymentResponse> RefundPaymentAsync(
            RefundPaymentRequest refundRequest,
            ILambdaContext context)
        {
            RefundPaymentResponse refundResponse = null;

            try
            {
                if (FormatValue.IsNull(refundRequest))
                    throw ResponseStatusException.ResponseStatusFactory.BadRequest(
                        "Refund payment request is required.");

                InvokeResponse response =
                    await InvokeAsync(
                        "scanpay_refund_payment",
                        JsonConvert.SerializeObject(refundRequest),
                        context);

                if (FormatValue.NotNull(response))
                {
                    string payload =
                        MemoryStreamToString(response.Payload);

                    if (FormatValue.NotEmptyValue(payload))
                    {
                        refundResponse =
                            JsonConvert.DeserializeObject<RefundPaymentResponse>(
                                payload);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(
                    "ProcessorOperation::RefundPaymentAsync",
                    ex,
                    context);

                throw;
            }

            return refundResponse;
        }
    }
}
