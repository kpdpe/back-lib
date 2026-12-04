using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Amazon.Lambda.Model;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Processor.Model;
using ScanPay.ReloadableCardModel;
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
        public static async Task<MyWallet> GetWalletAsync(GetWalletRequest request, ILambdaContext context, string countryCode = "us")
        {
            MyWallet wallet = null;
            try
            {
                if (request.UseCacheData)
                {
                    wallet = MemcachedStore.Get<MyWallet>(MemcachedStore.GetCacheKey(MemcachedStore.USER_WALLET_FORMAT_KEY, request.AccountID), context);
                }

                if (FormatValue.IsNull(wallet))
                {
                    InvokeResponse response = await InvokeAsync("scanpay_get_wallet", JsonConvert.SerializeObject(request), context, countryCode);
                    if (FormatValue.NotNull(response))
                    {
                        string responseWallet = MemoryStreamToString(response.Payload);
                        if (FormatValue.NotEmptyValue(responseWallet))
                        {
                            wallet = JsonConvert.DeserializeObject<MyWallet>(responseWallet);

                            if (request.UseCacheData)
                            {
                                if (FormatValue.NotNull(wallet))
                                {
                                    MemcachedStore.Add<MyWallet>(MemcachedStore.GetCacheKey(MemcachedStore.USER_WALLET_FORMAT_KEY, request.AccountID), wallet, context);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("DataService::GetWalletAsync", ex.Message, context);
            }

            return wallet;
        }

        public static async Task RefreshWalletAsync(string accountID, ILambdaContext context)
        {
            if (FormatValue.NotEmptyValue(accountID))
            {
                MyWallet cachedWallet = MemcachedStore.Get<MyWallet>(MemcachedStore.GetCacheKey(
                    MemcachedStore.USER_WALLET_FORMAT_KEY, accountID), context);

                if (FormatValue.NotNull(cachedWallet))
                {
                    // need to refresh it.
                    GetWalletRequest request = new GetWalletRequest()
                    {
                        AccountID = accountID,
                        UseCacheData = false,
                        WalletContent = new GetWalletContent { GetBankAccounts = true, GetChargeCards = true }
                    };

                    MyWallet wallet = await GetWalletAsync(request, context);
                    if (FormatValue.NotNull(wallet))
                    {
                        MemcachedStore.Update<MyWallet>(MemcachedStore.GetCacheKey(
                         MemcachedStore.USER_WALLET_FORMAT_KEY, accountID), wallet, context);
                    }
                }
            }
        }

        public static async Task<List<CashPocket>> GetCashPocketsAsync(string walletID, ILambdaContext context)
        {
            TimeSpent timeSpent = new TimeSpent("WalletManager::GetCashPocketsAsync", context);

            List<CashPocket> cashPockets = new List<CashPocket>();
            try
            {
                var attrValues = new Dictionary<string, AttributeValue>()
                {
                    { ":v_WalletID", new AttributeValue(walletID) }
                };

                QueryRequest request = new QueryRequest()
                {
                    TableName = "CashPocket",
                    IndexName = "WalletID-index",
                    KeyConditionExpression = "WalletID = :v_WalletID",
                    ExpressionAttributeValues = attrValues
                };

                IEnumerable<CashPocketDb> pockets = DbCRUD<CashPocketDb>.Query(request, context);
                if (FormatValue.NotNull(pockets))
                {
                    foreach (CashPocketDb pocket in pockets)
                    {
                        if (FormatValue.NotNull(pocket))
                        {
                            Currency currency = new Currency();
                            if (FormatValue.NotEmptyValue(pocket.CurrencyJson))
                            {
                                currency = JsonConvert.DeserializeObject<Currency>(pocket.CurrencyJson);
                            }

                            decimal availableBalance = 0;
                            decimal pendingBalance = 0;

                            if (FormatValue.NotEmptyValue(pocket.AvailableBalance))
                            {
                                availableBalance = await Encryption.DecryptPocketBalanceAsync(pocket.CashPocketID, pocket.AvailableBalance, context);
                            }

                            if (FormatValue.NotEmptyValue(pocket.PendingBalance))
                            {
                                pendingBalance = await Encryption.DecryptPocketBalanceAsync(pocket.CashPocketID, pocket.PendingBalance, context);
                            }

                            CashPocket cashPocket = new CashPocket()
                            {
                                AvailableBalance = availableBalance,
                                CashPocketID = pocket.CashPocketID,
                                Currency = currency,
                                PendingBalance = pendingBalance,
                                WalletID = pocket.WalletID
                            };

                            cashPockets.Add(cashPocket);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("WalletOperation::GetCashPockets", ex.Message, context);
            }
            finally
            {
                timeSpent.Stop();
            }

            return cashPockets;
        }

        public static async Task<CashPocket> GetCashPocketAsync(string walletID, string currencyCode, ILambdaContext context)
        {
            TimeSpent timeSpent = new TimeSpent("WalletManager::GetCashPocketAsync", context);

            CashPocket cashPocket = new CashPocket();
            try
            {
                List<CashPocket> pockets = await GetCashPocketsAsync(walletID, context);
                foreach (CashPocket pocket in pockets)
                {
                    if (FormatValue.NotNull(pocket))
                    {
                        if (FormatValue.IsEqual(pocket.Currency.Code, currencyCode))
                        {
                            cashPocket = pocket;
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("WalletOperation::GetCashPocketAsync", ex.Message, context);
            }
            finally
            {
                timeSpent.Stop();
            }

            return cashPocket;
        }

        public static CardToken GetCard(string accountID, string cardID, ILambdaContext context)
        {
            CardToken card = null;
            try
            {
                CardDb item = DbCRUD<CardDb>.Read(cardID, context);
                card = new CardToken()
                {
                    CardID = item.CardID,
                    ExpirationMonth = item.ExpirationMonth,
                    ExpirationYear = item.ExpirationYear,
                    LastFourDigits = item.LastFourDigits,
                    Token = item.Token,
                    Type = item.CardType.ToUpper(),
                    Brand = item.CardBrand.ToUpper(),
                    Processor = item.ProcessorName,
                    PaymentMethodID = item.PaymentMethodID,
                    StatusState = item.StatusState.ToUpper(),
                    ClientSecret = item.ClientSecret,
                    Runway = item.Runway,
                    AppName = item.AppName,
                };
            }
            catch (Exception ex)
            {
                Logger.LogError("WalletOperation::GetCard", ex.Message, context);
            }

            return card;
        }

        public static List<CardToken> GetCards(string walletID, ILambdaContext context)
        {
            List<CardToken> cardTokens = new List<CardToken>();

            try
            {
                var attrValues = new Dictionary<string, AttributeValue>();
                attrValues.Add(":v_WalletID", new AttributeValue(walletID));

                QueryRequest request = new QueryRequest()
                {
                    TableName = "Card",
                    IndexName = "WalletID-index",
                    KeyConditionExpression = "WalletID = :v_WalletID",
                    ExpressionAttributeValues = attrValues
                };

                IEnumerable<CardDb> cards = DbCRUD<CardDb>.Query(request, context);
                if (FormatValue.NotNull(cards))
                {
                    foreach (CardDb card in cards)
                    {
                        if (FormatValue.NotNull(card))
                        {
                            CardToken cardToken = GetCard(card.AccountID, card.CardID, context);
                            cardTokens.Add(cardToken);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("WalletOperation::GetCards", ex.Message, context);
            }

            return cardTokens;
        }

        public static async Task<List<MyReloadableCard>> GetMyReloadableCardsAsync(string accountID, ILambdaContext context)
        {
            TimeSpent timeSpent = new TimeSpent("WalletManager::GetMyReloadableCardsAsync", context);
            List<MyReloadableCard> cards = new List<MyReloadableCard>();
            try
            {
                GetMyReloadableCardsRequest request = new GetMyReloadableCardsRequest()
                {
                    AccountID = accountID
                };

                InvokeResponse response = await InvokeAsync("scanpay_get_my_reloadable_cards", JsonConvert.SerializeObject(request), context);
                if (FormatValue.NotNull(response))
                {
                    string cardsJson = MemoryStreamToString(response.Payload);
                    if (FormatValue.NotEmptyValue(cardsJson))
                    {
                        cards = JsonConvert.DeserializeObject<List<MyReloadableCard>>(cardsJson);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogErrorAndThrow("WalletOperation::GetReloadableCards", ex, context);
            }
            finally
            {
                timeSpent.Stop();
            }

            return cards;
        }

        public static BankToken GetBankAccount(string accountID, string bankID, ILambdaContext context)
        {
            BankToken bank = null;
            try
            {
                BankAccountDb item = DbCRUD<BankAccountDb>.Read(bankID, context);
                bank = new BankToken()
                {
                    AccountType = item.BankAccountType.ToUpper(),
                    BankID = item.BankID,
                    LastFourDigits = item.LastFourDigits,
                    Name = item.BankName.ToUpper(),
                    Token = item.Token,
                    Processor = item.ProcessorName,
                    ClientSecret = item.ClientSecret,
                    MicroDepositVerifyType = item.MicroDepositVerifyType,
                    StatusState = item.StatusState.ToUpper(),
                    PaymentMethodID = item.PaymentMethodID
                };
            }
            catch (Exception ex)
            {
                Logger.LogError("WalletOperation::GetBankAccount", ex, context);
            }
            return bank;
        }

        public static async Task<List<BankToken>> GetBanksAsync(string walletID, ILambdaContext context)
        {
            List<BankToken> bankTokens = new List<BankToken>();

            try
            {
                var attrValues = new Dictionary<string, AttributeValue>();
                attrValues.Add(":v_WalletID", new AttributeValue(walletID));

                QueryRequest request = new QueryRequest()
                {
                    TableName = "Bank",
                    IndexName = "WalletID-index",
                    KeyConditionExpression = "WalletID = :v_WalletID",
                    ExpressionAttributeValues = attrValues
                };

                IEnumerable<BankAccountDb> banks = DbCRUD<BankAccountDb>.Query(request, context);
                if (FormatValue.NotNull(banks))
                {
                    foreach (BankAccountDb bank in banks)
                    {
                        if (FormatValue.NotNull(bank))
                        {
                            BankToken bankToken = GetBankAccount(bank.AccountID, bank.BankID, context);
                            bankTokens.Add(bankToken);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("WalletOperation::GetBanks", ex, context);
            }

            return bankTokens;
        }

        public static async Task<MyWallet> GetWalletAsync(string accountID, GetWalletContent walletContent, ILambdaContext context, bool useCache = true)
        {
            MyWallet wallet = null;
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    if (useCache)
                    {
                        // try cache first
                        wallet = MemcachedStore.Get<MyWallet>(
                            MemcachedStore.GetCacheKey(MemcachedStore.USER_WALLET_FORMAT_KEY, accountID), context);
                    }

                    if (FormatValue.IsNull(wallet))
                    {
                        // get it from db and add to cache 
                        AccountDb dbItem = DbCRUD<AccountDb>.Read(accountID, context);
                        if (FormatValue.NotNull(dbItem))
                        {
                            List<CardToken> cards = new List<CardToken>();
                            List<BankToken> banks = new List<BankToken>();
                            List<CashPocket> pockets = new List<CashPocket>();
                            List<MyReloadableCard> reloadableCards = new List<MyReloadableCard>();
                            CashPocket activePocket = new CashPocket();

                            string walletID = dbItem.WalletID;
#if CONCURRENCY
                    // run get concurrently - optimize performance 
                    Task taskGetCash = null;
                    Task taskGetCards = null;
                    Task taskGetBanks = null;
                    Task taskGetPockets = null;
                    Task taskGetReloadables = null;

                    if (walletContent.GetCash)
                    {
                        taskGetCash = Task.Run(async () => activePocket = await GetCashPocketAsync(walletID, dbItem.CurrencyCode));
                    }

                    if (walletContent.GetChargeCards)
                    {
                        taskGetCards = Task.Run(() => cards = GetCards(walletID));
                    }

                    if (walletContent.GetBankAccounts)
                    {
                        taskGetBanks = Task.Run(async () => banks = await GetBanksAsync(walletID));
                    }

                    if (walletContent.GetCashPockets)
                    {
                        taskGetPockets = Task.Run(async () => pockets = await GetCashPocketsAsync(walletID));
                    }

                    if (walletContent.GetReloadableCards)
                    {
                        taskGetReloadables = Task.Run(async () => reloadableCards = await GetMyReloadableCardsAsync(accountID));
                    }

                    if (FormatValue.NotNull(taskGetCash))
                    {
                        await taskGetCash;
                    }

                    if (FormatValue.NotNull(taskGetCards))
                    {
                        await taskGetCards;
                    }

                    if (FormatValue.NotNull(taskGetBanks))
                    {
                        await taskGetBanks;
                    }

                    if (FormatValue.NotNull(taskGetPockets))
                    {
                        await taskGetPockets;
                    }

                    if (FormatValue.NotNull(taskGetReloadables))
                    {
                        await taskGetReloadables;
                    }
#else
                            if (walletContent.GetCash)
                            {
                                activePocket = await GetCashPocketAsync(walletID, dbItem.CurrencyCode, context);
                            }

                            if (walletContent.GetChargeCards)
                            {
                                cards = GetCards(walletID, context);
                            }

                            if (walletContent.GetBankAccounts)
                            {
                                banks = await GetBanksAsync(walletID, context);
                            }

                            if (walletContent.GetCashPockets)
                            {
                                pockets = await GetCashPocketsAsync(walletID, context);
                            }

                            if (walletContent.GetReloadableCards)
                            {
                                reloadableCards = await GetMyReloadableCardsAsync(accountID, context);
                            }

                            if (walletContent.GetCryptoCurrencies)
                            {
                                //!TODO: add crypto later
                            }
#endif
                            wallet = new MyWallet()
                            {
                                AccountID = accountID,
                                WalletID = walletID,
                                ChargeCards = cards,
                                BankAccounts = banks,
                                CashPockets = pockets,
                                ReloadableCards = reloadableCards,
                                ActiveCashPocket = activePocket
                            };

                            if (useCache)
                            {
                                MemcachedStore.Add<MyWallet>(
                                    MemcachedStore.GetCacheKey(MemcachedStore.USER_WALLET_FORMAT_KEY, accountID), wallet, context);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("WalletOperation::GetWallet", ex, context);
            }

            return wallet;
        }
    }
}
