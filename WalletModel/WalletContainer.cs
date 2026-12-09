using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Processor.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Wallet.Model
{
    public class WalletContainer : BaseLambdaClass
    {
        protected string _accountID = "";
        protected string _walletID = "";

        protected WalletContainer()
        {
        }

        public WalletContainer(string accountID, ILambdaContext context)
            : base(context)
        {
            _accountID = accountID;
        }

        public async Task<string> GetWalletIDAsync()
        {
            if(FormatValue.NotEmptyValue(_walletID))
            {
                return _walletID;
            }

            if (FormatValue.NotEmptyValue(_accountID))
            {
                AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(_accountID, _context);
                if (FormatValue.NotNull(dbAccount))
                {
                    _walletID = dbAccount.WalletID;
                }
            }

            return _walletID;
        }

        public async Task<List<WalletPaymentSource>> GetCardPaymentSourcesAsync()
        {
            List<WalletPaymentSource> cardPaymentSources = new List<WalletPaymentSource>();
            try
            {
                List<WalletPaymentSource> paymentSources = await GetPaymentSourcesAsync();
                foreach (WalletPaymentSource paymentSource in paymentSources)
                {
                    if (PaymentMethods.StringToMethod(paymentSource.PaymentSourceType) == PaymentMethods.Method.ChargeCard
                        || PaymentMethods.StringToMethod(paymentSource.PaymentSourceType) == PaymentMethods.Method.DebitCard)
                    {
                        cardPaymentSources.Add(paymentSource);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Wallet::GetCardPaymentSourcesAsync", ex, _context);
                throw;
            }

            return cardPaymentSources;
        }

        public async Task<List<WalletPaymentSource>> GetBankPaymentSourcesAsync()
        {
            List<WalletPaymentSource> bankPaymentSources = new List<WalletPaymentSource>();
            try
            {
                List<WalletPaymentSource> paymentSources = await GetPaymentSourcesAsync();
                foreach (WalletPaymentSource paymentSource in paymentSources)
                {
                    if (PaymentMethods.StringToMethod(paymentSource.PaymentSourceType) == PaymentMethods.Method.Ach)
                    {
                        bankPaymentSources.Add(paymentSource);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Wallet::GetBankPaymentSourcesAsync", ex, _context);
                throw;
            }

            return bankPaymentSources;
        }

        public async Task<List<WalletPaymentSource>> GetPayPalPaymentSourcesAsync()
        {
            List<WalletPaymentSource> paypalPaymentSources = new List<WalletPaymentSource>();
            try
            {
                List<WalletPaymentSource> paymentSources = await GetPaymentSourcesAsync();
                foreach (WalletPaymentSource paymentSource in paymentSources)
                {
                    if (PaymentMethods.StringToMethod(paymentSource.PaymentSourceType) == PaymentMethods.Method.PayPal)
                    {
                        paypalPaymentSources.Add(paymentSource);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Wallet::GetPayPalPaymentSourcesAsync", ex, _context);
                throw;
            }

            return paypalPaymentSources;
        }

        public async Task<List<WalletPaymentSource>> GetPayPalCommercePaymentSourcesAsync()
        {
            List<WalletPaymentSource> paypalPaymentSources = new List<WalletPaymentSource>();
            try
            {
                List<WalletPaymentSource> paymentSources = await GetPaymentSourcesAsync();
                foreach (WalletPaymentSource paymentSource in paymentSources)
                {
                    if (ProcessorType.StringToType(paymentSource.Processor) == ProcessorType.Type.PayPalCommerce)
                    {
                        paypalPaymentSources.Add(paymentSource);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Wallet::GetPayPalCommercePaymentSourcesAsync", ex, _context);
                throw;
            }

            return paypalPaymentSources;
        }

        public async Task<List<WalletPaymentSource>> GetVenmoPaymentSourcesAsync()
        {
            List<WalletPaymentSource> venmoPaymentSources = new List<WalletPaymentSource>();
            try
            {
                List<WalletPaymentSource> paymentSources = await GetPaymentSourcesAsync();
                foreach (WalletPaymentSource paymentSource in paymentSources)
                {
                    if (PaymentMethods.StringToMethod(paymentSource.PaymentSourceType) == PaymentMethods.Method.PayPal)
                    {
                        venmoPaymentSources.Add(paymentSource);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Wallet::GetVenmoPaymentSourcesAsync", ex, _context);
                throw;
            }

            return venmoPaymentSources;
        }

        public async Task<List<WalletPaymentSource>> GetStablecoinPaymentSourcesAsync()
        {
            List<WalletPaymentSource> stablecoinPaymentSources = new List<WalletPaymentSource>();
            try
            {
                List<WalletPaymentSource> paymentSources = await GetPaymentSourcesAsync();
                foreach (WalletPaymentSource paymentSource in paymentSources)
                {
                    if (PaymentMethods.StringToMethod(paymentSource.PaymentSourceType) == PaymentMethods.Method.Crypto)
                    {
                        stablecoinPaymentSources.Add(paymentSource);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Wallet::GetStablecoinPaymentSourcesAsync", ex, _context);
                throw;
            }

            return stablecoinPaymentSources;
        }

        public async Task<List<WalletPaymentSource>> GetPaymentSourcesAsync()
        {
            List<WalletPaymentSource> paymentSources = new List<WalletPaymentSource>();
            try
            {
                string walletID = await GetWalletIDAsync();

                if (FormatValue.NotEmptyValue(walletID))
                {
                    var attrValues = new Dictionary<string, AttributeValue>();
                    attrValues.Add(":v_WalletID", new AttributeValue(walletID));

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "PaymentSource",
                        IndexName = "WalletID-index",
                        KeyConditionExpression = "WalletID = :v_WalletID",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<WalletPaymentSourceDb> paymentSourceDbs = DbCRUD<WalletPaymentSourceDb>.QueryAsync(request, _context);
                    if (FormatValue.NotNull(paymentSourceDbs))
                    {
                        await foreach (WalletPaymentSourceDb paymentSourceDb in paymentSourceDbs)
                        {
                            WalletPaymentSource paymentSource = WalletOperation.WalletPaymentSourceFromDb(paymentSourceDb);
                            paymentSources.Add(paymentSource);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Wallet::GetCardPaymentSourcesAsync", ex, _context);
                throw;
            }

            return paymentSources;
        }


        public async Task<List<CardToken>> GetCardTokensAsync()
        {
            List<CardToken> cardTokens = new List<CardToken>();
            try
            {
                List<WalletPaymentSource> paymentSources = await GetCardPaymentSourcesAsync();
                foreach (WalletPaymentSource paymentSource in paymentSources)
                {
                    cardTokens.Add(CardTokenFromPaymentSource(paymentSource));
                }
                // GIVE-3066: the same physical card can have one payment-source row
                // per past donation, so the saved-card dropdown listed the same card
                // once per row. Keep one token per card (brand + last four + expiry).
                cardTokens = DeduplicateCardTokens(cardTokens);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"Wallet::GetCards", ex, _context);
                throw;
            }

            return cardTokens;
        }

        // One entry per physical card: two rows with the same brand, last four
        // digits and expiry are the same card saved more than once. A row that
        // cannot be identified (no brand or last four) is kept as-is. When the
        // copies of a card differ by status, a 'ready' copy is kept so the card
        // stays usable for payment.
        private static List<CardToken> DeduplicateCardTokens(List<CardToken> tokens)
        {
            Dictionary<string, CardToken> seen = new Dictionary<string, CardToken>(StringComparer.OrdinalIgnoreCase);
            List<CardToken> deduped = new List<CardToken>();
            foreach (CardToken token in tokens)
            {
                string brand = (token.Brand ?? "").Trim();
                string lastFour = (token.LastFourDigits ?? "").Trim();
                if (string.IsNullOrEmpty(brand) || string.IsNullOrEmpty(lastFour))
                {
                    deduped.Add(token);
                    continue;
                }
                string key = brand + "|" + lastFour + "|" + token.ExpirationMonth + "|" + token.ExpirationYear;
                if (!seen.TryGetValue(key, out CardToken existing))
                {
                    seen[key] = token;
                    deduped.Add(token);
                }
                else if (!IsCardReady(existing) && IsCardReady(token))
                {
                    deduped[deduped.IndexOf(existing)] = token;
                    seen[key] = token;
                }
            }
            return deduped;
        }

        private static bool IsCardReady(CardToken token)
        {
            if (token == null || string.IsNullOrEmpty(token.StatusState)) return false;
            return StatusStateType.StringToStatus(token.StatusState) == StatusStateType.Type.Ready;
        }

        public CardToken CardTokenFromPaymentSourceDb(WalletPaymentSourceDb paymentSourceDb)
        {
            if (paymentSourceDb == null)
                throw ResponseStatusFactory.NotFound("Payment source not found.");

            return new CardToken()
            {
                CardID = paymentSourceDb.PaymentSourceID,
                LastFourDigits = paymentSourceDb.Last4,
                Processor = paymentSourceDb.Processor,
                PaymentMethodID = paymentSourceDb.PaymentMethodID,
                StatusState = paymentSourceDb.StatusState?.ToUpper() ?? "",
                ClientSecret = paymentSourceDb.ClientSecret,
                NickName = paymentSourceDb.NickName,
                Country = paymentSourceDb.Country,
                ExpirationMonth = paymentSourceDb.ExpirationMonth,
                ExpirationYear = paymentSourceDb.ExpirationYear,
                Type = paymentSourceDb.CardType?.ToUpper() ?? "",
                Brand = paymentSourceDb.CardBrand?.ToUpper() ?? "",
            };
        }

        public CardToken CardTokenFromPaymentSource(WalletPaymentSource paymentSource)
        {
            return new CardToken()
            {
                CardID = paymentSource.PaymentSourceID,
                LastFourDigits = paymentSource.Last4,
                Processor = paymentSource.Processor,
                PaymentMethodID = paymentSource.PaymentMethodID,
                StatusState = paymentSource.StatusState.ToUpper(),
                ClientSecret = paymentSource.ClientSecret,
                NickName = paymentSource.NickName,
                Country = paymentSource.Country,
                ExpirationMonth = paymentSource.ExpirationMonth,
                ExpirationYear = paymentSource.ExpirationYear,
                Type = paymentSource.CardType.ToUpper(),
                Brand = paymentSource.CardBrand.ToUpper(),
            };
        }

        public BankToken BankTokenFromPaymentSourceDb(WalletPaymentSourceDb paymentSourceDb)
        {
            return new BankToken()
            {
                AccountType = paymentSourceDb.BankAccountType.ToUpper(),
                BankID = paymentSourceDb.PaymentSourceID,
                LastFourDigits = paymentSourceDb.Last4,
                Name = paymentSourceDb.BankName.ToUpper(),
                Processor = paymentSourceDb.Processor,
                ClientSecret = paymentSourceDb.ClientSecret,
                MicroDepositVerifyType = paymentSourceDb.MicroDepositVerifyType,
                StatusState = paymentSourceDb.StatusState.ToUpper(),
                PaymentMethodID = paymentSourceDb.PaymentMethodID,
                NickName = paymentSourceDb.NickName,
                Country = paymentSourceDb.Country,  
            };
        }

        public BankToken BankTokenFromPaymentSource(WalletPaymentSource paymentSource)
        {
            return new BankToken()
            {
                AccountType = paymentSource.BankAccountType.ToUpper(),
                BankID = paymentSource.PaymentSourceID,
                LastFourDigits = paymentSource.Last4,
                Name = paymentSource.BankName.ToUpper(),
                Processor = paymentSource.Processor,
                ClientSecret = paymentSource.ClientSecret,
                MicroDepositVerifyType = paymentSource.MicroDepositVerifyType,
                StatusState = paymentSource.StatusState.ToUpper(),
                PaymentMethodID = paymentSource.PaymentMethodID,
                NickName = paymentSource.NickName,
                Country = paymentSource.Country,
            };
        }


        public async Task<CardToken> GetCardTokenAsync(string cardID)
        {
            CardToken cardToken = null;
            try
            {
                // try payment source db first
                WalletPaymentSourceDb dbWalletPaymentSource = await DbCRUD<WalletPaymentSourceDb>.ReadAsync(cardID, _context);
                if (FormatValue.NotNull(dbWalletPaymentSource))
                {
                    cardToken = CardTokenFromPaymentSourceDb(dbWalletPaymentSource);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("WalletContainer::GetCardTokenAsync", ex, _context);
                throw;
            }

            return cardToken;
        }

        public async Task<BankToken> GetBankTokenAsync(string bankID)
        {
            BankToken bankToken = null;
            try
            {
                // try payment source db first
                WalletPaymentSourceDb dbWalletPaymentSource = await DbCRUD<WalletPaymentSourceDb>.ReadAsync(bankID, _context);
                if (FormatValue.NotNull(dbWalletPaymentSource))
                {
                    bankToken = BankTokenFromPaymentSourceDb(dbWalletPaymentSource);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("WalletContainer::GetBankTokenAsync", ex, _context);
                throw;
            }

            return bankToken;
        }

        public async Task<WalletPaymentSource> DetermineDefaultPaymentSourceAsync(string walletID, List<CardToken> cards, List<BankToken> banks) 
        {
            // !TODO: REVISIT
            WalletPaymentSource defaultPaymentSource = null;

            if ((cards.Count > 0) || (banks.Count > 0)) 
            { 
                if((cards.Count == 1) && (banks.Count == 0))
                {
                    if (StatusStateType.StringToStatus(cards[0].StatusState) == StatusStateType.Type.Ready)
                    {
                        defaultPaymentSource = new WalletPaymentSource()
                        {
                            PaymentMethodID = cards[0].PaymentMethodID,
                            PaymentSourceID = cards[0].CardID,
                            PaymentSourceName = $"{cards[0].Brand} - xxxx{cards[0].LastFourDigits}",
                            PaymentSourceType = PaymentMethods.MethodToString(PaymentMethods.Method.ChargeCard),
                            StatusState = cards[0].StatusState,
                            WalletID = walletID
                        };
                    }
                }
                else if ((cards.Count == 0) && (banks.Count == 1)) 
                {
                    if (StatusStateType.StringToStatus(banks[0].StatusState) == StatusStateType.Type.Ready)
                    {
                        defaultPaymentSource = new WalletPaymentSource()
                        {
                            PaymentMethodID = banks[0].PaymentMethodID,
                            PaymentSourceID = banks[0].BankID,
                            PaymentSourceName = $"{banks[0].Name} - xxxx{banks[0].LastFourDigits}",
                            PaymentSourceType = PaymentMethods.MethodToString(PaymentMethods.Method.Ach),
                            StatusState = banks[0].StatusState,
                            WalletID = walletID
                        };
                    }
                }
                else if((cards.Count > 0) && (banks.Count > 0))
                {
#if false
                    // pick the first bank -- ach processing is cheaper than card
                    if (StatusStateType.StringToStatus(banks[0].StatusState) == StatusStateType.Type.Ready)
                    {
                        defaultPaymentSource = new DefaultPaymentSource()
                        {
                            PaymentMethodID = banks[0].PaymentMethodID,
                            PaymentSourceID = banks[0].BankID,
                            PaymentSourceName = $"{banks[0].Name} - xxxx{banks[0].LastFourDigits}",
                            PaymentSourceType = PaymentMethods.MethodToString(PaymentMethods.Method.Ach),
                            StatusState = banks[0].StatusState,
                            WalletID = walletID
                        };
                    }
#endif
                }

                // set default and refresh cache
                await SetDefaultPaymentSourceAsync(defaultPaymentSource);
            }

            return defaultPaymentSource;
        }

        public async Task<WalletPaymentSource> GetDefaultPaymentSourceAsync()
        {
            WalletPaymentSource defaultPaymentSource = null;

            WalletDb dbWallet = await DbCRUD<WalletDb>.ReadAsync(await GetWalletIDAsync(), _context);
            if (FormatValue.NotNull(dbWallet))
            {
                defaultPaymentSource = dbWallet.DefaultPaymentSource;

            }

            return defaultPaymentSource;
        }

        public async Task<WalletPaymentSource> GetDefaultPaymentSourceAsync(List<CardToken> cards, List<BankToken> banks) 
        {
            WalletPaymentSource defaultPaymentSource = null;

            WalletDb dbWallet = await DbCRUD<WalletDb>.ReadAsync(await GetWalletIDAsync(), _context);
            if (FormatValue.NotNull(dbWallet)) 
            { 
                defaultPaymentSource = dbWallet.DefaultPaymentSource;
                if (FormatValue.NotNull(defaultPaymentSource))
                {
                    // empty default instance
                    if (FormatValue.NotEmptyValue(defaultPaymentSource.PaymentSourceID))
                    {
                        // is there a single payment source -> becomes default
                        defaultPaymentSource = await DetermineDefaultPaymentSourceAsync(dbWallet.WalletID, cards, banks);                    
                    }
                }
                else 
                { 
                    // is there a single payment source -> becomes default
                    defaultPaymentSource = await DetermineDefaultPaymentSourceAsync(dbWallet.WalletID, cards, banks);     
                }
            }

            return defaultPaymentSource;
        }

        public async Task SetDefaultPaymentSourceAsync(WalletPaymentSource defaultPaymentSource)
        {
            string walletID = await GetWalletIDAsync();
            await DbCRUD<WalletDb>.UpdateAsync(walletID, _context, put: () => new WalletDb
            {
                DefaultPaymentSource = defaultPaymentSource,
                LastUpdate = DefaultValue.UtcNow()
            });
        }

        public async Task<List<BankToken>> GetBankTokensAsync()
        {
            List<BankToken> bankTokens = new List<BankToken>();
            try
            {
                List<WalletPaymentSource> bankPaymentSources = await GetBankPaymentSourcesAsync();
                foreach (WalletPaymentSource paymentSource in bankPaymentSources)
                {
                    BankToken bankToken = BankTokenFromPaymentSource(paymentSource);
                    bankTokens.Add(bankToken);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("WalletContainer::GetBankTokens", ex, _context);
                throw;
            }

            return bankTokens;
        }


        public async Task<List<StablecoinToken>> GetStablecoinsAsync()
        {
            List<WalletPaymentSource> paymentSources = await GetStablecoinPaymentSourcesAsync();
            List<StablecoinToken> coins = new List<StablecoinToken>();
            foreach (WalletPaymentSource paymentSource in paymentSources)
            {
                StablecoinToken coin = new StablecoinToken()
                {
                    Address = paymentSource.CoinAddress,
                    Network = paymentSource.Network,
                    PaymentMethodID = paymentSource.PaymentMethodID,
                    Processor = paymentSource.Processor,
                    ClientSecret = paymentSource.ClientSecret,
                    TokenCurrency = paymentSource.TokenCurrency
                };

                coins.Add(coin);
            }

            return coins;
        }

        public async Task<List<VenmoToken>> GetVenmoTokensAsync()
        {
            List<WalletPaymentSource> paymentSources = await GetVenmoPaymentSourcesAsync();
            List<VenmoToken> venmos = new List<VenmoToken>();
            foreach (WalletPaymentSource paymentSource in paymentSources)
            {
                VenmoToken venmo = new VenmoToken()
                {
                    Processor = paymentSource.Processor,
                    Token = paymentSource.VenmoToken,
                    UserID = paymentSource.VenmoUserID,
                    Username = paymentSource.VenmoUsername,
                    CustomerID = paymentSource.VenmoCustomerID,
                    PayerAccountID = paymentSource.AccountID,
                    PaymentSourceID = paymentSource.PaymentSourceID,
                    StatusState = paymentSource.StatusState,
                    NickName = paymentSource.NickName
                };

                venmos.Add(venmo);
            }

            return venmos;
        }

        public async Task<List<PayPalToken>> GetPayPalTokensAsync()
        {
            List<WalletPaymentSource> paymentSources = await GetPayPalPaymentSourcesAsync();
            List<PayPalToken> paypals = new List<PayPalToken>();
            foreach (WalletPaymentSource paymentSource in paymentSources)
            {
                PayPalToken paypal = new PayPalToken()
                {
                    Processor = paymentSource.Processor,
                    PayerAccountID = paymentSource.AccountID,
                    Country = paymentSource.Country,
                    PayerID = paymentSource.PayPalPayerID,
                    Email = paymentSource.PayPalEmail,
                    Token = paymentSource.PayPalToken,
                    CustomerID = paymentSource.PayPalCustomerID,
                    StatusState = paymentSource.StatusState,
                    PaymentSourceID = paymentSource.PaymentSourceID
                };

                paypals.Add(paypal);
            }

            return paypals;
        }

        public async Task<List<VenmoToken>> GetPayPalVenmoTokensAsync()
        {
            List<WalletPaymentSource> paymentSources = await GetVenmoPaymentSourcesAsync();
            List<VenmoToken> venmos = new List<VenmoToken>();
            foreach (WalletPaymentSource paymentSource in paymentSources)
            {
                VenmoToken venmo = new VenmoToken()
                {
                    Processor = paymentSource.Processor,
                    Token = paymentSource.VenmoToken,
                    UserID = paymentSource.VenmoUserID,
                    Username = paymentSource.VenmoUsername,
                    CustomerID = paymentSource.VenmoCustomerID,
                    PayerAccountID = paymentSource.AccountID,
                    PaymentSourceID = paymentSource.PaymentSourceID,
                    StatusState = paymentSource.StatusState,
                    NickName = paymentSource.NickName
                };

                venmos.Add(venmo);
            }

            return venmos;
        }


        public async Task<List<PayPalCommerceToken>> GetPayPalCommercePayPalTokensAsync()
        {
            List<WalletPaymentSource> paymentSources = await GetPayPalCommercePaymentSourcesAsync();
            List<PayPalCommerceToken> paypals = new List<PayPalCommerceToken>();
            foreach (WalletPaymentSource paymentSource in paymentSources)
            {
                if (FormatValue.Equals(paymentSource.PaymentSourceType, PaymentMethods.MethodToString(PaymentMethods.Method.PayPalCommercePayPal)))
                {
                    PayPalCommerceToken paypal = new PayPalCommerceToken()
                    {
                        Processor = paymentSource.Processor,
                        PayerAccountID = paymentSource.AccountID,
                        Country = paymentSource.Country,
                        PayerID = paymentSource.PayPalPayerID,
                        Email = paymentSource.PayPalEmail,
                        Token = paymentSource.PayPalToken,
                        CustomerID = paymentSource.PayPalCustomerID,
                        StatusState = paymentSource.StatusState,
                        PaymentSourceID = paymentSource.PaymentSourceID,
                        FundingSource = PaymentMethods.MethodToString(PaymentMethods.Method.PayPalCommercePayPal), 
                    };

                    paypals.Add(paypal);
                }
            }

            return paypals;
        }

        public async Task<List<PayPalCommerceToken>> GetPayPalCommerceVenmoTokensAsync()
        {
            List<WalletPaymentSource> paymentSources = await GetPayPalCommercePaymentSourcesAsync();
            List<PayPalCommerceToken> paypals = new List<PayPalCommerceToken>();
            foreach (WalletPaymentSource paymentSource in paymentSources)
            {
                if (FormatValue.Equals(paymentSource.PaymentSourceType, PaymentMethods.MethodToString(PaymentMethods.Method.PayPalCommerceVenmo)))
                {
                    PayPalCommerceToken paypal = new PayPalCommerceToken()
                    {
                        Processor = paymentSource.Processor,
                        PayerAccountID = paymentSource.AccountID,
                        Country = paymentSource.Country,
                        PayerID = paymentSource.VenmoUserID,
                        Email = paymentSource.VenmoUsername,
                        Token = paymentSource.VenmoToken,
                        CustomerID = paymentSource.VenmoCustomerID,
                        StatusState = paymentSource.StatusState,
                        PaymentSourceID = paymentSource.PaymentSourceID,
                        FundingSource = PaymentMethods.MethodToString(PaymentMethods.Method.PayPalCommerceVenmo),
                    };

                    paypals.Add(paypal);
                }
            }

            return paypals;
        }
    }
}
