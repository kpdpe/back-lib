using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class CardCharged
    {
        [JsonProperty("brand")]
        public string Brand { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("type")]
        public string Type { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("last_4")]
        public string Last4 { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("holder_name")]
        public string HolderName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("zip")]
        public string Zip { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("exp_month")]
        public int ExpMonth { get; set; } = 0;

        [JsonProperty("exp_year")]
        public int ExpYear { get; set; } = 0;

        [JsonProperty("processor")]
        public string Processor { get; set; } = ProcessorType.TypeToString(ProcessorType.Type.Stripe);

        [JsonProperty("payment_method_id")]
        public string PaymentMethodID { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class BankAccountCharged
    {
        [JsonProperty("last_4")]
        public string Last4 { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("holder_name")]
        public string HolderName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("bank_name")]
        public string BankName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("routing_number")]
        public string RoutingNumber { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("processor")]
        public string Processor { get; set; } = ProcessorType.TypeToString(ProcessorType.Type.Stripe);

        [JsonProperty("payment_method_id")]
        public string PaymentMethodID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("type")]
        public string Type { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_holder_type")]
        public string AccountHolderType { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class CryptoCharged
    {
        [JsonProperty("processor")]
        public string Processor { get; set; } = ProcessorType.TypeToString(ProcessorType.Type.Stripe);

        [JsonProperty("coin_address")]
        public string Address { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("network")]
        public string Network { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("token_currency")]
        public string TokenCurrency { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class VenmoCharged
    {
        [JsonProperty("username")]
        public string Username { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("userid")]
        public string UserID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("token")]
        public string Token { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_method_nonce")]
        public string PaymentMethodNonce { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("customer_id")]
        public string CustomerID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ref_transaction_id")]
        public string RefTransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        // recurring support
        [JsonProperty("payment_source_id")]
        public string PaymentSourceID { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class PayPalCharged
    {
        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("token")]
        public string Token { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payer_id")]
        public string PayerID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_method_nonce")]
        public string PaymentMethodNonce { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("customer_id")]
        public string CustomerID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ref_transaction_id")]
        public string RefTransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        // recurring support
        [JsonProperty("payment_source_id")]
        public string PaymentSourceID { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class PayPalCommerceCharged
    {
        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("token")]
        public string Token { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payer_id")]
        public string PayerID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_source_id")]
        public string PaymentSourceID { get; set; } = DefaultValue.EMPTY_STRING;

        // status of vault - might need to harvest it from webhook for late arrival token
        [JsonProperty("payment_method_status")]
        public string PaymentMethodStatus { get; set; } = DefaultValue.EMPTY_STRING;

        // customer_id for the transaction 
        [JsonProperty("customer_id")]
        public string CustomerID { get; set; } = DefaultValue.EMPTY_STRING;

        // platform transaction_id
        [JsonProperty("ref_transaction_id")]
        public string RefTransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("username")]
        public string Username { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("userid")]
        public string UserID { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class TransactionDetails
    {
        // status of the transactiopn 
        [JsonProperty("campaign_id")]
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        // status of the transactiopn 
        [JsonProperty("status")]
        public string Status { get; set; } = DefaultValue.EMPTY_STRING;

        // message for the status -- like error message if bad status
        [JsonProperty("status_message")]
        public string StatusMessage { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction_id")]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction_number")]
        public string TransactionNumber { get; set; } = DefaultValue.EMPTY_STRING;

        // maps to fund_type in journaldb: payment_method - charge_card, debit_card, ach, etc.  
        [JsonProperty("transaction_type")]
        public string TransactionType { get; set; } = DefaultValue.EMPTY_STRING;

        // maps to fund_type_id in journaldb: payment_method_id - charge_card, debit_card, ach, etc.  
        [JsonProperty("transaction_type_id")]
        public string TransactionTypeID { get; set; } = DefaultValue.EMPTY_STRING;

        // id of the payer account - onetime=empty string, otherwise - payer account id
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // email of the payer
        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        // source of the transaction (maps to SourceReference) - donate, offering,...,etc
        [JsonProperty("source")]
        public string Source { get; set; } = DefaultValue.EMPTY_STRING;

        // funding source: venmo / paypal - support for PayPalCommerce
        [JsonProperty("funding_source")]
        public string FundingSource { get; set; } = DefaultValue.EMPTY_STRING;

        // source id of the transaction (maps to SourceReferenceTypeID) - donate, offering,...,etc
        [JsonProperty("source_type_id")]
        public string SourceTypeID { get; set; } = DefaultValue.EMPTY_STRING;

        // account id for the owner of the source (maps to SourceReferenceAccountID) -- ie owner of the campaign/donate 
        [JsonProperty("source_owner_id")]
        public string SourceOwnerID { get; set; } = DefaultValue.EMPTY_STRING;

        // account id for the owner of the source (maps to SourceReferenceAccountName) -- ie owner of the campaign/donate 
        [JsonProperty("source_owner_name")]
        public string SourceOwnerName { get; set; } = DefaultValue.EMPTY_STRING;

        // account type for the owner of the source (maps to SourceReferenceAccountType) -- ie owner of the campaign/donate 
        [JsonProperty("source_owner_type")]
        public string SourceOwnerType { get; set; } = DefaultValue.EMPTY_STRING;

        // maps to note
        [JsonProperty("reason")]
        public string Reason { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("Settlement_id")]
        public string SettlementID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("Settlement_date")]
        public DateTime? SettlementDate { get; set; } = null;

        // maps to payamount = total amount + tip 
        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0;

        // total = amount + tax + shipping
        [JsonProperty("total_amount")]
        public decimal TotalAmount { get; set; } = 0;

        // total payment amount = total amount + tip
        [JsonProperty("shipping_amount")]
        public decimal ShippingAmount { get; set; } = 0;

        // total payment amount = total amount + tip
        [JsonProperty("total_pay_amount")]
        public decimal TotalPayAmount { get; set; } = 0;

        [JsonProperty("card_charged")]
        public CardCharged? CardCharged { get; set; } = null;

        [JsonProperty("bankaccount_charged")]
        public BankAccountCharged? BankAccountCharged { get; set; } = null;

        [JsonProperty("crypto_charged")]
        public CryptoCharged? CryptoCharged { get; set; } = null;

        [JsonProperty("venmo_charged")]
        public VenmoCharged? VenmoCharged { get; set; } = null;

        [JsonProperty("paypal_charged")]
        public PayPalCharged? PayPalCharged { get; set; } = null;

        [JsonProperty("paypal_commerce_charged")]
        public PayPalCommerceCharged? PayPalCommerceCharged { get; set; } = null;

        [JsonProperty("payment_intent_id")]
        public string PaymentIntentID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("redirect_url")]
        public string RedirectUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_intent_client_secret")]
        public string PaymentIntentClientSecret { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("sponsor_username")]
        public string SponsorUsername { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("qrcode_url")]
        public string QRCodeUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("order_id")]
        public string OrderID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("receipt_url")]
        public string ReceipttUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("charge_id")]
        public string ChargeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("default_bank_account")]
        public bool UseDefaultBankAccount { get; set; } = true;

        [JsonProperty("application_fee")]
        public ApplicationFee? ApplicationFee { get; set; } = null;

        [JsonProperty("payer_cover_amount")]
        public bool PayerCoverAmount { get; set; } = false;
    }
}
