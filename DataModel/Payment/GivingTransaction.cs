using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class GivingRecord
    {
        [JsonProperty("social_post_id")]
        public string SocialPostID { get; set; } = "";
        [Newtonsoft.Json.JsonProperty("sms_message_id")]
        public string SmsMessageID { get; set; } = "";

        [JsonProperty("date_time")]
        public DateTime DateTime { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("payer_account_id")]
        public string PayerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payer_profile_image")]
        public string PayerProfileImage { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("sponsor_account_id")]
        public string SponsorAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("zip")]
        public string Zip { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("give_method")]
        public string Method { get; set; } = PaymentMethods.MethodToString(PaymentMethods.Method.ChargeCard);

        [JsonProperty("last4")]
        public string Last4 { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0;

        [JsonProperty("processing_fee_amount")]
        public decimal ProcessorFeeAmount { get; set; } = 0;

        [JsonProperty("tip_amount")]
        public decimal TipAmount { get; set; } = 0;

        [JsonProperty("payer_cover_fees")]
        public bool PayerCoverFees { get; set; } = false;

        [JsonProperty("payer_cover_amount")]
        public decimal PayerCoverAmount { get; set; } = 0;

        [JsonProperty("application_fee_amount")]
        public decimal ApplicationFeeAmount { get; set; } = 0;

        [JsonProperty("discounted_platform_fee_amount")]
        public decimal DiscountedPlatformFeeAmount { get; set; } = 0;

        [JsonProperty("application_fee_amount_saved")]
        public decimal ApplicationFeeAmountSave { get; set; } = 0;

        [JsonProperty("markup_amount")]
        public decimal MarkupAmount { get; set; } = 0;

        [JsonProperty("recurring")]
        public bool Recurring { get; set; } = false;
    
        [JsonProperty("payment_source_id")]
        public string PaymentSourceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("charge_id")]
        public string ChargeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_source_type")]
        public string PaymentSourceType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("tax_receipt_url")]
        public string TaxReceiptURL { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("key_values")]
        public List<KeyValuePair<string, string>> KeyValues { get; set; } = new List<KeyValuePair<string, string>>();

        [JsonProperty("applied_promo_codes")]
        public List<AppliedPromoCode>? AppliedPromoCodes { get; set; } = null;

        [JsonProperty("donation_type")]
        public string DonationType { get; set; } = DataModel.Model.DonationType.TypeToString(DataModel.Model.DonationType.Type.Onetime);

        [JsonProperty("meta_data")]
        public Dictionary<string, string> MetaData { get; set; } = new();
    }

    public class GivingTransaction
    {
        [JsonProperty("payee_account_id")]
        public string PayeeAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payee_account_name")]
        public string PayeeAccountName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payee_account_type")]
        public string PayeeAccountType { get; set; } = AccountType.TypeToString(AccountType.Type.Organization);

        [JsonProperty("payee_city")]
        public string PayeeCity { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payee_state")]
        public string PayeeState { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign")]
        public string Campaign { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_id")]
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_type")]
        public string CampaignType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_type_id")]
        public string CampaignTypeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("location")]
        public string Location { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction_id")]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("xref_id")]
        public string XRefID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("giving_record")]
        public GivingRecord? Record { get; set; } = null;
    }
}
