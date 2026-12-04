using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    /// <summary>
    /// This table is used for all payment sources to support donor giving: card, bank, stablecoins, venmo, and paypal for now. 
    /// !TODO: We will be deprecating the payment source support tables: Card, Bank, CardProcessor and AchProcessor.
    /// For now, make it backwards compatible all new adds will be to PaymentSource table only. On read, will read legacy tables and bring data over to 
    /// payment sour
    /// </summary>
   
    [Alias("PaymentSource")]
    public class WalletPaymentSourceDb
    {
        [PrimaryKey]
        public string PaymentSourceID { get; set; } = DefaultValue.EMPTY_STRING;

        public string PaymentSourceName { get; set; } = DefaultValue.EMPTY_STRING;

        public string PaymentSourceType { get; set; } = PaymentMethods.MethodToString(PaymentMethods.Method.ChargeCard);

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // ATTENTION - make this an index
        public string WalletID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string Country { get; set; } = CountryCode.TypeToCode(CountryCode.Type.US);

        public string Processor { get; set; } = ProcessorType.TypeToString(ProcessorType.Type.Stripe);

        public bool RecurringUse { get; set; } = true;

        public string NickName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Last4 { get; set; } = DefaultValue.EMPTY_STRING;

        public string PaymentMethodID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ClientSecret { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Pending);

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        // charge card - start
        public int ExpirationMonth { get; set; } = 0;

        public int ExpirationYear { get; set; } = 0;

        public string CardType { get; set; } = DefaultValue.EMPTY_STRING;

        public string CardBrand { get; set; } = DefaultValue.EMPTY_STRING;

        public string CardCustomerID { get; set; } = DefaultValue.EMPTY_STRING;
        // charge card - end

        // bank account - start
        public string BankAccountType { get; set; } = DefaultValue.EMPTY_STRING;

        public string BankName { get; set; } = DefaultValue.EMPTY_STRING;
        
        public string FinancialConnectionID { get; set; } = DefaultValue.EMPTY_STRING;

        public string MicroDepositVerifyType { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountHolderType { get; set; } = DefaultValue.EMPTY_STRING;

        public string BankCustomerID { get; set; } = DefaultValue.EMPTY_STRING;
        // bank account - end

        // crypto - start
        public string CoinAddress { get; set; } = DefaultValue.EMPTY_STRING;

        public string Network { get; set; } = DefaultValue.EMPTY_STRING;

        public string TokenCurrency { get; set; } = DefaultValue.EMPTY_STRING;

        public string CryptoCustomerID { get; set; } = DefaultValue.EMPTY_STRING;
        // crypto - end

        // venmo - start
        public string VenmoUsername { get; set; } = DefaultValue.EMPTY_STRING;

        public string VenmoUserID { get; set; } = DefaultValue.EMPTY_STRING;

        public string VenmoToken { get; set; } = DefaultValue.EMPTY_STRING;

        public string VenmoCustomerID { get; set; } = DefaultValue.EMPTY_STRING;

        // venmo - end

        // paypal - start
        public string PayPalEmail { get; set; } = DefaultValue.EMPTY_STRING;

        public string PayPalPayerID { get; set; } = DefaultValue.EMPTY_STRING;

        public string PayPalToken { get; set; } = DefaultValue.EMPTY_STRING;

        public string PayPalCustomerID { get; set; } = DefaultValue.EMPTY_STRING;
        // paypal - end

        public string PayPalTokenVaultStatus { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
