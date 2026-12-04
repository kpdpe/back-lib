using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Processor.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Payment.Model
{
    public class OneTimePayRequest: LambdaRequest
    {
        [Newtonsoft.Json.JsonProperty("social_post_id")]
        public string SocialPostID { get; set; } = "";
        [Newtonsoft.Json.JsonProperty("sms_message_id")]
        public string SmsMessageID { get; set; } = "";


        [JsonProperty("additional_information_version")]
        public string AdditionalInformationVersion { get; set; } = "";

        [JsonProperty("additional_info")]
        public List<DataFieldItem> AdditionalInfo { get; set; } = new();

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction_type")]
        public int TransactionType { get; set; } = -1;

        [JsonProperty("transaction_type_id")]
        public string TransactionTypeID { get; set; } = DefaultValue.EMPTY_STRING; // locationID, eventID, receiptID,...,etc.  

        [JsonProperty("payment_source_id")]
        public string PaymentSourceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_source_type")]
        public string PaymentSourceType { get; set; } = PaymentMethods.MethodToString(PaymentMethods.Method.NoPayment);

        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0;

        [JsonProperty("tip_amount")]
        public decimal TipAmount { get; set; } = 0;

        [JsonProperty("payer_account_id")]
        public string PayerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payer_name")]
        public string PayerName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payer_email")]
        public string PayerEmail { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payer_zip")]
        public string PayerZip { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_intent_id")]
        public string PaymentIntentID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("sponsor_username")]
        public string SponsorUsername { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("no_share_giving")]
        public bool NoShareGiving { get; set; } = false;

        [JsonProperty("future_use")]
        public bool FutureUse { get; set; } = false;

        [JsonProperty("existing_payment_source")]
        public bool ExistingPaymentSource { get; set; } = false;

        [JsonProperty("key_values")]
        public List<KeyValuePair<string, string>> KeyValues { get; set; } = new List<KeyValuePair<string, string>>();

        [JsonProperty("payer_cover_amount")]
        public decimal PayerCoverAmount { get; set; } = 0;

        [JsonProperty("allow_payer_cover_amount")]
        public bool AllowPayerCoverAmount { get; set; } = false;

        [JsonProperty("recurring_frequency")]
        public string RecurringFrequency { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email_optin")]
        public bool EmailOptIn { get; set; } = true;

        [JsonProperty("create_account")]
        public bool CreateAccount { get; set; } = false;

        [JsonProperty("action_id")]
        public string ActionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email_id")]
        public string EmailID { get; set; } = DefaultValue.EMPTY_STRING;

        // support front-end confirmation transactions -- use to notate an transaction update.
        [JsonProperty("transaction_id")]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("paypal_commerce")]
        public PayPalCommercePayment PayPalCommercePayment { get; set; } = null;

        [JsonProperty("meta_data")]
        public Dictionary<string, string> MetaData { get; set; } = new();

        [JsonProperty("sponsorship_purchase", NullValueHandling = NullValueHandling.Ignore)]
        public SponsorshipPurchaseSelection SponsorshipPurchase { get; set; }
    }
}
