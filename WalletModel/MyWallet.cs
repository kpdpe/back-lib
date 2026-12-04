using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Processor.Model;
using ScanPay.Utility.Model;
using System.Collections.Generic;

namespace ScanPay.Wallet.Model
{
    public class MyWallet
    { 
        [JsonProperty("wallet_id")]
        public string WalletID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("charge_cards")]
        public List<CardToken> ChargeCards { get; set; } = new List<CardToken>();

        [JsonProperty("bank_accounts")]
        public List<BankToken> BankAccounts { get; set; } = new List<BankToken>();

        [JsonProperty("stable_coins")]
        public List<StablecoinToken> Stablecoins { get; set; } = new List<StablecoinToken>();

        [JsonProperty("venmo_accounts")]
        public List<VenmoToken> Venmos { get; set; } = new List<VenmoToken>();

        [JsonProperty("paypal_accounts")]
        public List<PayPalToken> PayPals { get; set; } = new List<PayPalToken>();

        [JsonProperty("paypal_commerce_paypal_accounts")]
        public List<PayPalCommerceToken> PayPalCommercePayPals { get; set; } = new List<PayPalCommerceToken>();

        [JsonProperty("paypal_commerce_venmo_accounts")]
        public List<PayPalCommerceToken> PayPalCommerceVenmos { get; set; } = new List<PayPalCommerceToken>();

        [JsonProperty("default_payment_source")]
        public WalletPaymentSource DefaultPaymentSource { get; set; } = null;
    }
}
