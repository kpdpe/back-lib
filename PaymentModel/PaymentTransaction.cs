using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Payment.Model
{
    // subscriptin payments and direct charge for handling dispute and NSF
    public class PaymentRecord
    {
        // date/time of the payment
        [JsonProperty("date_time")]
        public DateTime DateTime { get; set; } = DefaultValue.UtcNow();

        // organization_id
        [JsonProperty("payer_account_id")]
        public string PayerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // organization name
        [JsonProperty("payer_name")]
        public string PayerName { get; set; } = DefaultValue.EMPTY_STRING;

        // card, ach, or transfer
        [JsonProperty("pay_method")]
        public string Method { get; set; } = PaymentMethods.MethodToString(PaymentMethods.Method.ChargeCard);

        // last4 of card or bank account 
        [JsonProperty("last4")]
        public string Last4 { get; set; } = DefaultValue.EMPTY_STRING;

        // payment amount
        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0;

        // payment source from organization's wallet
        [JsonProperty("payment_source_id")]
        public string PaymentSourceID { get; set; } = DefaultValue.EMPTY_STRING;

        // direct transfer - withdraw from organization
        [JsonProperty("charge_id")]
        public string ChargeID { get; set; } = DefaultValue.EMPTY_STRING;

        // direct transfer - payout to organization
        [JsonProperty("payout_id")]
        public string PayoutID { get; set; } = DefaultValue.EMPTY_STRING;

        // bill, dispute, nsf,...,etc. 
        [JsonProperty("source_type")]
        public string SourceType { get; set; } = DefaultValue.EMPTY_STRING;

        // billing_id,...,etc.
        [JsonProperty("source_type_id")]
        public string SourceTypeID { get; set; } = DefaultValue.EMPTY_STRING;

        // account within the organization that caused: dispute, nsf,...etc.  
        [JsonProperty("source_Account_id")]
        public string SourceAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // note/description for the transaction  
        [JsonProperty("note")]
        public string Note { get; set; } = DefaultValue.EMPTY_STRING;

        // promo code used
        [JsonProperty("applied_promo_codes")]
        public List<AppliedPromoCode> AppliedPromoCodes { get; set; } = null;

        [JsonProperty("category")]
        public string Category { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("billing_cycle")]
        public string BillingCycle { get; set; } = DefaultValue.EMPTY_STRING;

        // credit or debit 
        [JsonProperty("entry_type")]
        public string EntryType { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class PaymentTransaction
    {
        [JsonProperty("transaction_id")]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction_type")]
        public string Type { get; set; } = TransactionType.TypeToString(TransactionType.Type.Subscription);

        [JsonProperty("xref_id")]
        public string XRefID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_record")]
        public PaymentRecord Record { get; set; } = null;
    }
}
