using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class WalletPaymentSource
    {
        [JsonProperty("wallet_id")]
        public string WalletID { get; set; } = DefaultValue.EMPTY_STRING;

        // the payment method that can be use to make payment
        [JsonProperty("payment_method_id")]
        public string PaymentMethodID { get; set; } = DefaultValue.EMPTY_STRING;

        // source type = card, bank, crypto, venmo, paypal...,etc
        [JsonProperty("payment_source_type")]
        public string PaymentSourceType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_source_name")]
        public string PaymentSourceName { get; set; } = DefaultValue.EMPTY_STRING;

        // card = cardid, bank = bankid,..,etc.
        [JsonProperty("payment_source_id")]
        public string PaymentSourceID { get; set; } = DefaultValue.EMPTY_STRING;

        // verified, ready,..,etc.
        [JsonProperty("status_state")]
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Ready);

        // country
        [JsonProperty("country")]
        public string Country { get; set; } = CountryCode.TypeToCode(CountryCode.Type.US);

        // which processor - stripe, braintree,..,etc
        [JsonProperty("processor")]
        public string Processor { get; set; } = ProcessorType.TypeToString(ProcessorType.Type.Stripe);

        // is this reusable for recurring payment... crypto is only for one time reuse - no automated recurring. 
        [JsonProperty("recurring_use")]
        public bool RecurringUse { get; set; } = true;

        // added so can lookup a wallet with an account id, otherwise, we need to query account table to get wallet id 
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("nick_name")]
        public string NickName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("last_4")]
        public string Last4 { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("client_secret")]
        public string ClientSecret { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("runway")]
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("last_update")]
        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        [JsonProperty("expiration_month")]
        public int ExpirationMonth { get; set; } = 0;

        [JsonProperty("expiration_year")]
        public int ExpirationYear { get; set; } = 0;

        [JsonProperty("card_type")]
        public string CardType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("card_brand")]
        public string CardBrand { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("card_customer_id")]
        public string CardCustomerID { get; set; } = DefaultValue.EMPTY_STRING;
        // charge card - end

        // bank account - start
        [JsonProperty("bank_account_type")]
        public string BankAccountType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("bank_name")]
        public string BankName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("financial_connection_id")]
        public string FinancialConnectionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("micro_deposit_verify_type")]
        public string MicroDepositVerifyType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_holder_type")]
        public string AccountHolderType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("bank_customer_id")]
        public string BankCustomerID { get; set; } = DefaultValue.EMPTY_STRING;
        // bank account - end

        // crypto - start
        [JsonProperty("coin_address")]
        public string CoinAddress { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("network")]
        public string Network { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("token_currency")]
        public string TokenCurrency { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("crypto_customer_id")]
        public string CryptoCustomerID { get; set; } = DefaultValue.EMPTY_STRING;
        // crypto - end

        // venmo - start
        [JsonProperty("venmo_username")]
        public string VenmoUsername { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("venms_userid")]
        public string VenmoUserID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("venmo_token")]
        public string VenmoToken { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("venmo_customer_id")]
        public string VenmoCustomerID { get; set; } = DefaultValue.EMPTY_STRING;
        // venmo - end

        [JsonProperty("paypal_email")]
        public string PayPalEmail { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("paypal_payer_id")]
        public string PayPalPayerID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("paypal_token")]
        public string PayPalToken { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("paypal_customer_id")]
        public string PayPalCustomerID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("paypal_token_vault_status")]
        public string PayPalTokenVaultStatus { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
