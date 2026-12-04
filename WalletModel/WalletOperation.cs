using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Amazon.Lambda.Model;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Processor.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Wallet.Model
{
    public class WalletOperation : BaseLambdaClass
    {
        public static async Task<MyWallet> GetWalletAsync(GetWalletRequest request, ILambdaContext context, bool useCache=true)
        {
            MyWallet wallet = null;
            try
            {
                if (useCache)
                {
                    wallet = MemcachedStore.Get<MyWallet>(MemcachedStore.GetCacheKey(MemcachedStore.WALLET_FORMAT_KEY, request.AccountID), context);
                }
                if (FormatValue.IsNull(wallet))
                {
                    GetWalletContent walletContent = request.WalletContent;
                    if (FormatValue.IsNull(walletContent))
                    {
                        walletContent = new GetWalletContent() { GetBankAccounts = true, GetChargeCards = true, 
                            GetPayPals=true, GetStablecoins=true, GetVenmos=true };
                    }

                    List<CardToken> cards = new List<CardToken>();
                    List<BankToken> banks = new List<BankToken>();
                    List<StablecoinToken> coins = new List<StablecoinToken>();
                    List<VenmoToken> venmos = new List<VenmoToken>();
                    List<PayPalToken> paypals = new List<PayPalToken>();
                    List<PayPalCommerceToken> paypalCommerceVenmos = new List<PayPalCommerceToken>();
                    List<PayPalCommerceToken> paypalCommercePayPals = new List<PayPalCommerceToken>();

                    WalletPaymentSource defaultPaymentSource = null;
                    WalletContainer container = new WalletContainer(request.AccountID, context);
                    string walletID = await container.GetWalletIDAsync();
                    if (FormatValue.NotEmptyValue(walletID))
                    {

                        if (walletContent.GetChargeCards)
                        {
                            cards = await container.GetCardTokensAsync();
                        }

                        if (walletContent.GetBankAccounts)
                        {
                            banks = await container.GetBankTokensAsync();
                        }

                        if (walletContent.GetStablecoins)
                        {
                            coins = await container.GetStablecoinsAsync();
                        }

                        if (walletContent.GetVenmos)
                        {
                            venmos = await container.GetVenmoTokensAsync();
                        }

                        if (walletContent.GetPayPals)
                        {
                            paypals = await container.GetPayPalTokensAsync();
                        }

                        if (walletContent.GetPayPalCommerceVenmos)
                        {
                            paypalCommerceVenmos = await container.GetPayPalCommerceVenmoTokensAsync();
                        }

                        if (walletContent.GetPayPalCommercePayPals)
                        {
                            paypalCommercePayPals = await container.GetPayPalCommercePayPalTokensAsync();
                        }

                        defaultPaymentSource = await container.GetDefaultPaymentSourceAsync();
                        wallet = new MyWallet()
                        {
                            AccountID = request.AccountID,
                            BankAccounts = banks,
                            ChargeCards = cards,
                            PayPals = paypals,
                            Stablecoins = coins,
                            Venmos = venmos,
                            PayPalCommercePayPals = paypalCommercePayPals,
                            PayPalCommerceVenmos = paypalCommerceVenmos,
                            DefaultPaymentSource = defaultPaymentSource,
                            WalletID = await container.GetWalletIDAsync()
                        };

                        if (useCache)
                        {
                            MemcachedStore.AddOrUpdate<MyWallet>(MemcachedStore.GetCacheKey(MemcachedStore.WALLET_FORMAT_KEY, request.AccountID), wallet, context);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("WalletOperation::GetWalletAsync", ex, context);
                throw;
            }

            return wallet;
        }

        public static async Task<MyWallet> GetWalletAsync(string accountID, GetWalletContent walletContent, ILambdaContext context, bool useCache=true)
        {
            MyWallet wallet = null;
            try
            {
                GetWalletRequest request = new GetWalletRequest()
                {
                    AccountID = accountID,
                    WalletContent = walletContent
                };

                wallet = await GetWalletAsync(request, context, useCache);

            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("WalletOperation::GetWalletAsync", ex, context);
                throw;
            }

            return wallet;
        }

        public static async Task<MyWallet> GetWalletAsync(string accountID, ILambdaContext context, bool useCache = true)
        {
            MyWallet wallet = null;
            try
            {
                GetWalletContent walletContent = new GetWalletContent() { GetBankAccounts = true, GetChargeCards = true };

                GetWalletRequest request = new GetWalletRequest()
                {
                    AccountID = accountID,
                    WalletContent = walletContent
                };

                wallet = await GetWalletAsync(request, context, useCache);

            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("WalletOperation::GetWalletAsync", ex, context);
                throw;
            }

            return wallet;
        }

        public static async Task RefreshWalletCacheAsync(string accountID, ILambdaContext context, bool checkCacheExists = true)
        {
            try
            {
                MyWallet wallet = null;
                    
                if (FormatValue.NotEmptyValue(accountID))
                {
                    if (checkCacheExists)
                    {
                        wallet = MemcachedStore.Get<MyWallet>(
                            MemcachedStore.GetCacheKey(MemcachedStore.WALLET_FORMAT_KEY, accountID), context);
                    }

                    if (FormatValue.NotNull(wallet) || (!checkCacheExists))
                    {
                        // cache exists, refresh it
                        // need to refresh it.
                        GetWalletRequest request = new GetWalletRequest()
                        {
                            AccountID = accountID,
                            WalletContent = new GetWalletContent()
                        };

                        wallet = await GetWalletAsync(request, context, false);

                        if(FormatValue.NotNull(wallet))
                        { 
                            MemcachedStore.AddOrUpdate<MyWallet>(
                                    MemcachedStore.GetCacheKey(MemcachedStore.WALLET_FORMAT_KEY, accountID), wallet, context);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("WalletOperation::RefreshWalletCacheAsync", ex, context);
                throw;
            }
        }

        public static async Task SetDefaultPaymentSourceAsync(string accountID, WalletPaymentSource defaultPaymentSource, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    WalletContainer container = new WalletContainer(accountID, context);
                    await container.SetDefaultPaymentSourceAsync(defaultPaymentSource);
                    await RefreshWalletCacheAsync(accountID, context, false);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("WalletOperation::UpdateWalletCache", ex, context);
                throw;
            }
        }

        public static async Task SetDefaultPaymentSourceAsync(string accountID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    GetWalletContent getWalletContent = new GetWalletContent() { GetBankAccounts=true, GetChargeCards=true};
                    MyWallet wallet = await GetWalletAsync(accountID, getWalletContent, context, false);
                    if (FormatValue.NotNull(wallet))
                    {
                        WalletPaymentSource defaultPaymentSource = wallet.DefaultPaymentSource;

                        // only do this if default source is null
                        if (FormatValue.IsNull(defaultPaymentSource))
                        {
                            WalletContainer container = new WalletContainer(accountID, context);
                            defaultPaymentSource = await container.GetDefaultPaymentSourceAsync(wallet.ChargeCards, wallet.BankAccounts);
                            await container.SetDefaultPaymentSourceAsync(defaultPaymentSource);
                            await RefreshWalletCacheAsync(accountID, context, false);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("WalletOperation::SetDefaultPaymentSourceAsync", ex, context);
                throw;
            }
        }

        public static async Task<WalletPaymentSourceDb> BankAccountExistsAsync(string walletID, string paymentMethdodID, ILambdaContext context)
        {
            WalletPaymentSourceDb bankAccountDb = null;
            try
            {
                var attrValues = new Dictionary<string, AttributeValue>()
                {
                    { ":v_WalletID", new AttributeValue(walletID) },
                };

                QueryRequest request = new QueryRequest()
                {
                    TableName = "PaymentSource",
                    IndexName = "WalletID-index",
                    KeyConditionExpression = "WalletID = :v_WalletID",
                    ExpressionAttributeValues = attrValues
                };

                IAsyncEnumerable<WalletPaymentSourceDb> paymentSourceDbs = DbCRUD<WalletPaymentSourceDb>.QueryAsync(request, context);
                if (FormatValue.NotNull(paymentSourceDbs))
                {
                    foreach (WalletPaymentSourceDb paymnentSourceDb in await paymentSourceDbs.ToListAsync())
                    {
                        if (paymnentSourceDb.PaymentMethodID == paymentMethdodID)
                        {
                            bankAccountDb = paymnentSourceDb;
                            break;
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("WalletOperation::BankAccountExists", ex, context);
                throw;
            }

            return bankAccountDb;
        }

        public static async Task<string> CreateAsync(string accountID, ILambdaContext context)
        {
            string walletID = "";

            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    // only create if it does already have a wallet. 
                    AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
                    if (FormatValue.NotNull(dbAccount))
                    {
                        if (FormatValue.EmptyValue(dbAccount.WalletID))
                        {
                            walletID = FormatValue.NewID();
                            WalletDb item = new WalletDb()
                            {
                                WalletID = walletID,
                                CreateDate = DefaultValue.UtcNow(),
                                AccountID = accountID,
                                LastUpdate = DefaultValue.UtcNow(),
                                Runway = GetAlias(context)
                            };

                            await DbCRUD<WalletDb>.CreateAsync(item, context);
                            await DbCRUD<AccountDb>.UpdateAsync(accountID, context, put: () => new AccountDb
                            {
                                WalletID = walletID,
                                LastUpdate = DefaultValue.UtcNow()
                            });

                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("WalletOperation::CreateWallet", ex, context);
                throw;
            }

            return walletID;
        }

        public static async Task<WalletPaymentSource> GetDefaultPaymentSourceAsync(string accountID, ILambdaContext context)
        {
            WalletPaymentSource defaultPaymentSource = null;

            MyWallet wallet = await GetWalletAsync(accountID, context);
            if (FormatValue.NotNull(wallet))
            {
                defaultPaymentSource = wallet.DefaultPaymentSource;
            }

            return defaultPaymentSource;
        }

        public static async Task<WalletPaymentSource> GetTransferPaymentSourceAsync(string accountID, ILambdaContext context)
        {
            // this will look through the wallet for a Bank Account - and use it for handling dispute and other processor related charges
            WalletPaymentSource defaultPaymentSource = await GetDefaultPaymentSourceAsync(accountID, context);

            if (FormatValue.NotNull(defaultPaymentSource))
            {
                if (PaymentMethods.StringToMethod(defaultPaymentSource.PaymentSourceType) != PaymentMethods.Method.Ach)
                {
                    // if the current default is not a bank account, see if there is one.  Use it if there is.
                    WalletContainer container = new WalletContainer(accountID, context);
                    List<WalletPaymentSource> bankPaymentSources = await container.GetBankPaymentSourcesAsync();
                    if (FormatValue.NotNull(bankPaymentSources) && bankPaymentSources.Count > 0) 
                    {
                        // use the first ready bank payment source
                        foreach (WalletPaymentSource bankPaymentSource in bankPaymentSources) 
                        {
                            if (StatusStateType.StringToStatus(bankPaymentSource.StatusState) == StatusStateType.Type.Ready)
                            {
                                defaultPaymentSource = bankPaymentSource;
                                break;
                            }
                        }
                    }
                }
            }

            return defaultPaymentSource;
        }

        public static async Task<string> GetWalletIDAsync(string accountID, ILambdaContext context)
        {
            string walletID = "";

            AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
            if (FormatValue.NotNull(dbAccount))
            {
                walletID = dbAccount.WalletID;
            }

            return walletID;
        }

        public static async Task<string> GetWalletOwnerIDAsync(string walletID, ILambdaContext context)
        {
            string accountID = "";

            WalletDb dbWallet = await DbCRUD<WalletDb>.ReadAsync(walletID, context);
            if (FormatValue.NotNull(dbWallet))
            {
                accountID = dbWallet.AccountID;
            }

            return accountID;
        }

        public static async Task<string> CreateWalletAsync(string accountID, string currencyCode, ILambdaContext context)
        {
            string walletID = DefaultValue.EMPTY_STRING;

            try
            {
                CreateWalletRequest createRequest = new CreateWalletRequest()
                {
                    AccountID = accountID,
                    CurrencyCode = currencyCode
                };

                var response = await InvokeAsync("scanpay_create_wallet", JsonConvert.SerializeObject(createRequest), context);
                if (FormatValue.NotNull(response))
                {
                    walletID = MemoryStreamToString(response.Payload);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Account::CreateWalletAsync", ex, context);
                throw;
            }

            return walletID;
        }

        public static WalletPaymentSource WalletPaymentSourceFromDb(WalletPaymentSourceDb dbWalletPaymentSource)
        {
            WalletPaymentSource walletPaymentSource = null;

            if (FormatValue.NotNull(dbWalletPaymentSource)) 
            {
                walletPaymentSource = new WalletPaymentSource()
                {
                    AccountHolderType = dbWalletPaymentSource.AccountHolderType,
                    AccountID = dbWalletPaymentSource.AccountID,
                    BankAccountType = dbWalletPaymentSource.BankAccountType,
                    BankName = dbWalletPaymentSource.BankName,
                    CardBrand = dbWalletPaymentSource.CardBrand,
                    CardType = dbWalletPaymentSource.CardType,
                    ClientSecret = dbWalletPaymentSource.ClientSecret,
                    CoinAddress = dbWalletPaymentSource.CoinAddress,
                    Country = dbWalletPaymentSource.Country,
                    CreateDate = dbWalletPaymentSource.CreateDate,
                    ExpirationMonth = dbWalletPaymentSource.ExpirationMonth,
                    ExpirationYear = dbWalletPaymentSource.ExpirationYear,
                    FinancialConnectionID = dbWalletPaymentSource.FinancialConnectionID,
                    Last4 = dbWalletPaymentSource.Last4,
                    LastUpdate = dbWalletPaymentSource.LastUpdate,
                    MicroDepositVerifyType = dbWalletPaymentSource.MicroDepositVerifyType,
                    Network = dbWalletPaymentSource.Network,
                    NickName = dbWalletPaymentSource.NickName,
                    PaymentMethodID = dbWalletPaymentSource.PaymentMethodID,
                    PaymentSourceID = dbWalletPaymentSource.PaymentSourceID,
                    PaymentSourceName = dbWalletPaymentSource.PaymentSourceName,
                    PaymentSourceType = dbWalletPaymentSource.PaymentSourceType,
                    Processor = dbWalletPaymentSource.Processor,
                    RecurringUse = dbWalletPaymentSource.RecurringUse,
                    Runway = dbWalletPaymentSource.Runway,
                    StatusState = dbWalletPaymentSource.StatusState,
                    TokenCurrency = dbWalletPaymentSource.TokenCurrency,
                    WalletID = dbWalletPaymentSource.WalletID,
                    VenmoCustomerID = dbWalletPaymentSource.VenmoCustomerID,
                    VenmoToken = dbWalletPaymentSource.VenmoToken,
                    VenmoUserID = dbWalletPaymentSource.VenmoUserID,
                    VenmoUsername = dbWalletPaymentSource.VenmoUsername,
                    PayPalEmail = dbWalletPaymentSource.PayPalEmail,
                    PayPalPayerID = dbWalletPaymentSource.PayPalPayerID,
                    PayPalToken = dbWalletPaymentSource.PayPalToken,
                    PayPalCustomerID = dbWalletPaymentSource.PayPalCustomerID,
                    BankCustomerID = dbWalletPaymentSource.BankCustomerID,
                    CardCustomerID = dbWalletPaymentSource.CardCustomerID,
                    CryptoCustomerID = dbWalletPaymentSource.CryptoCustomerID,
                    PayPalTokenVaultStatus = dbWalletPaymentSource.PayPalTokenVaultStatus,
                };
            }

            return walletPaymentSource;
        }

        public static async Task AddPaymentSourceAsync(string paymentSourceID, CardToken cardToken, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(paymentSourceID))
                {
                    WalletPaymentSourceDb dbPaymentSource = new WalletPaymentSourceDb()
                    {
                        PaymentSourceID = paymentSourceID,
                        AccountID = cardToken.PayerAccountID,
                        CardCustomerID = cardToken.CustomerID,
                        Country = cardToken.Country,
                        CardBrand = cardToken.Brand,
                        CardType = cardToken.Type,
                        ClientSecret = cardToken.ClientSecret,
                        ExpirationMonth = cardToken.ExpirationMonth,
                        ExpirationYear = cardToken.ExpirationYear,
                        Last4 = cardToken.LastFourDigits,
                        NickName = cardToken.NickName,
                        PaymentMethodID = cardToken.PaymentMethodID,
                        Processor = ProcessorType.TypeToString(ProcessorType.Type.Stripe),
                        Runway = GetAlias(context),
                        StatusState = cardToken.StatusState,
                        WalletID = await WalletOperation.GetWalletIDAsync(cardToken.PayerAccountID, context),
                        PaymentSourceType = PaymentMethods.MethodToString(PaymentMethods.Method.ChargeCard),
                    };

                    await DbCRUD<WalletPaymentSourceDb>.CreateAsync(dbPaymentSource, context);
                    await WalletOperation.RefreshWalletCacheAsync(cardToken.PayerAccountID, context, false);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Wallet::AddPaymentSourceAsync", ex, context);
                throw;
            }
        }

        public static async Task AddPaymentSourceAsync(string paymentSourceID, BankToken bankToken, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(paymentSourceID))
                {
                    WalletPaymentSourceDb dbPaymentSource = new WalletPaymentSourceDb()
                    {
                        PaymentSourceID = paymentSourceID,
                        AccountID = bankToken.PayerAccountID,
                        ClientSecret = bankToken.ClientSecret,
                        Last4 = bankToken.LastFourDigits,
                        NickName = bankToken.NickName,
                        PaymentMethodID = bankToken.PaymentMethodID,
                        Processor = bankToken.Processor,
                        Runway = GetAlias(context),
                        StatusState = bankToken.StatusState,
                        WalletID = await WalletOperation.GetWalletIDAsync(bankToken.PayerAccountID, context),
                        PaymentSourceType = PaymentMethods.MethodToString(PaymentMethods.Method.Ach),
                        BankAccountType = bankToken.AccountType,
                        BankName = bankToken.Name,
                        FinancialConnectionID = bankToken.FinancialConnectionID,
                        MicroDepositVerifyType = bankToken.MicroDepositVerifyType
                    };

                    await DbCRUD<WalletPaymentSourceDb>.CreateAsync(dbPaymentSource, context);
                    await WalletOperation.RefreshWalletCacheAsync(bankToken.PayerAccountID, context, false);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Wallet::AddPaymentSourceAsync", ex, context);
                throw;
            }
        }

        public static async Task AddPaymentSourceAsync(string paymentSourceID, VenmoToken venmoToken, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(paymentSourceID))
                {
                    WalletPaymentSourceDb dbPaymentSource = new WalletPaymentSourceDb()
                    {
                        PaymentSourceID = paymentSourceID,
                        VenmoCustomerID = venmoToken.CustomerID,
                        VenmoToken = venmoToken.Token,
                        VenmoUserID = venmoToken.UserID,
                        VenmoUsername = venmoToken.Username,
                        AccountID = venmoToken.PayerAccountID,
                        PaymentSourceType = PaymentMethods.MethodToString(PaymentMethods.Method.Venmo),
                        WalletID = await WalletOperation.GetWalletIDAsync(venmoToken.PayerAccountID, context),
                        Runway = GetAlias(context),
                    };

                    await DbCRUD<WalletPaymentSourceDb>.CreateAsync(dbPaymentSource, context);
                    await WalletOperation.RefreshWalletCacheAsync(venmoToken.PayerAccountID, context, false);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Wallet::AddPaymentSourceAsync", ex, context);
                throw;
            }
        }

        public static async Task<List<VenmoToken>> GetVenmoTokensAsync(string accountID, ILambdaContext context)
        {
            List<VenmoToken> tokens = new List<VenmoToken>();
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    WalletContainer container = new WalletContainer(accountID, context);
                    tokens = await container.GetVenmoTokensAsync();
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("WalletOperation::GetVenmoTokensAsync", ex, context);
                throw;
            }

            return tokens;
        }

        public static async Task<List<PayPalToken>> GetPayPalTokensAsync(string accountID, ILambdaContext context)
        {
            List<PayPalToken> tokens = new List<PayPalToken>();
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    WalletContainer container = new WalletContainer(accountID, context);
                    tokens = await container.GetPayPalTokensAsync();
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("WalletOperation::GetPayPalTokensAsync", ex, context);
                throw;
            }

            return tokens;
        }

        public static async Task<List<PayPalCommerceToken>> GetPayPalCommerceVenmoTokensAsync(string accountID, ILambdaContext context)
        {
            List<PayPalCommerceToken> tokens = new List<PayPalCommerceToken>();
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    WalletContainer container = new WalletContainer(accountID, context);
                    tokens = await container.GetPayPalCommerceVenmoTokensAsync();
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("WalletOperation::GetPayPalCommerceTokensAsync", ex, context);
                throw;
            }

            return tokens;
        }

        public static async Task<List<PayPalCommerceToken>> GetPayPalCommercePayPalTokensAsync(string accountID, ILambdaContext context)
        {
            List<PayPalCommerceToken> tokens = new List<PayPalCommerceToken>();
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    WalletContainer container = new WalletContainer(accountID, context);
                    tokens = await container.GetPayPalCommercePayPalTokensAsync();
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("WalletOperation::GetPayPalCommerceTokensAsync", ex, context);
                throw;
            }

            return tokens;
        }

        public static async Task<List<CardToken>> GetCardTokensAsync(string accountID, ILambdaContext context)
        {
            List<CardToken> tokens = new List<CardToken>();
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    WalletContainer container = new WalletContainer(accountID, context);
                    tokens = await container.GetCardTokensAsync();
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("WalletOperation::GetCardTokensAsync", ex, context);
                throw;
            }

            return tokens;
        }

        public static async Task<CardToken> GetCardTokenAsync(string accountID, string cardID, ILambdaContext context)
        {
            CardToken token = null;
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    WalletContainer container = new WalletContainer(accountID, context);
                    token = await container.GetCardTokenAsync(cardID);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("WalletOperation::GetCardTokenAsync", ex, context);
                throw;
            }

            return token;
        }


        public static async Task<List<BankToken>> GetBankTokensAsync(string accountID, ILambdaContext context)
        {
            List<BankToken> tokens = new List<BankToken>();
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    WalletContainer container = new WalletContainer(accountID, context);
                    tokens = await container.GetBankTokensAsync();
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("WalletOperation::GetBankTokensAsync", ex, context);
                throw;
            }

            return tokens;
        }

        public static async Task<BankToken> GetBankTokenAsync(string accountID, string bankID, ILambdaContext context)
        {
            BankToken token = null;
            try
            {
                if(FormatValue.NotEmptyValue(accountID))
                {
                    WalletContainer container = new WalletContainer(accountID, context);
                    token = await container.GetBankTokenAsync(bankID);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("WalletOperation::GetBankTokenAsync", ex, context);
                throw;
            }

            return token;
        }

        public static async Task RemoveBankAccountAsync(string accountID, string bankID, ILambdaContext context)
        {
            try
            {
                WalletPaymentSourceDb dbBank = await DbCRUD<WalletPaymentSourceDb>.ReadAsync(bankID, context);
                if (FormatValue.NotNull(dbBank))
                {
                    await DbCRUD<WalletPaymentSourceDb>.DeleteAsync(bankID, context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("WalletOperation::RemoveBankAccountAsync", ex, context);
                throw;
            }
        }

        public static async Task RemoveCardAsync(string accountID, string cardID, ILambdaContext context)
        {
            try
            {
                WalletPaymentSourceDb dbCard = await DbCRUD<WalletPaymentSourceDb>.ReadAsync(cardID, context);
                if (FormatValue.NotNull(dbCard))
                {
                    await DbCRUD<WalletPaymentSourceDb>.DeleteAsync(cardID, context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("WalletOperation::RemoveCardAsync", ex, context);
                throw;
            }
        }
    }
}
