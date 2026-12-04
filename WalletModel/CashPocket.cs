using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Threading.Tasks;

namespace ScanPay.Wallet.Model
{
    public class CashPocket
    {
        [JsonProperty("pending_balance")]
        public decimal PendingBalance { get; set; } = 0;

        [JsonProperty("available_balance")]
        public decimal AvailableBalance { get; set; } = 0;

        [JsonProperty("currency")]
        public Currency Currency { get; set; } = new Currency();

        [JsonProperty("wallet_id")]
        public string WalletID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("cash_pocket_id")]
        public string CashPocketID { get; set; } = DefaultValue.EMPTY_STRING;

        protected async Task SaveAsync(string updatedByAccountID, string updatedByAccounytcountryCode, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(CashPocketID))
                {
                    string encryptedAvailableBalance = await Encryption.EncryptPocketBalanceAsync(CashPocketID, AvailableBalance, context);
                    string encryptedPendingBalance = await Encryption.EncryptPocketBalanceAsync(CashPocketID, PendingBalance, context);
                  
                    string availableBalanceValueDescription = FormatValue.Currency(AvailableBalance);
                    string pendingBalanceValueDescription = FormatValue.Currency(PendingBalance);

                    await DbCRUD<CashPocketDb>.UpdateAsync(CashPocketID, context, put:()=>new CashPocketDb { 
                        AvailableBalance= encryptedAvailableBalance, 
                        PendingBalance= encryptedPendingBalance,
                        LastUpdate = DefaultValue.UtcNow(),
                        UpdatedByAccountID = updatedByAccountID,
                        UpdatedByAccountCountryCode = updatedByAccounytcountryCode,
                        AvailableBalanceValueDescription = availableBalanceValueDescription,
                        PendingBalanceValueDescription = pendingBalanceValueDescription
                    });

                    // get account id that owns the wallet
                    WalletDb dbItem = await DbCRUD<WalletDb>.ReadAsync(WalletID, context);
                }
            }
            catch (Exception ex)
            {
                Logger.LogErrorAndThrow("Wallet::CashPocket", ex, null);
            }
        }

        public async Task CreditPendingBalanceAsync(string updatedByAccountID, decimal amount, string updatedByAccountCountry, ILambdaContext context)
        {
            PendingBalance += amount;
            await SaveAsync(updatedByAccountID, updatedByAccountCountry, context);
        }

        public async Task DebitPendingBalanceAsync(string updatedByAccountID, decimal amount, string updatedByAccountCountry, ILambdaContext context)
        {
            PendingBalance -= amount;
            await SaveAsync(updatedByAccountID, updatedByAccountCountry, context);
        }

        public async Task CreditAvailableBalanceAsync(string updatedByAccountID, decimal amount, string updatedByAccountCountry, ILambdaContext context)
        {
            AvailableBalance += amount;
            await SaveAsync(updatedByAccountID, updatedByAccountCountry, context);
        }

        public async Task DebitAvailableBalanceAsync(string updatedByAccountID, decimal amount, string updatedByAccountCountry, ILambdaContext context)
        {
            AvailableBalance -= amount;
            await SaveAsync(updatedByAccountID, updatedByAccountCountry, context);
        }
    }
}
