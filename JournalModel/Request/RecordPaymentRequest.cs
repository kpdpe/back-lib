using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;

namespace ScanPay.Journal.Model
{
    public class RecordPaymentRequest : LambdaRequest
    {
        [JsonProperty("payer_id")]
        public string PayerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payee_id")]
        public string PayeeAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payer_name")]
        public string PayerName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payer_email")]
        public string PayerEmail { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payer_zip")]
        public string PayerZip { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payee_name")]
        public string PayeeName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payer_wallet_id")]
        public string PayerWalletID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payee_wallet_id")]
        public string PayeeWalletID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("source_id")]
        public string SourceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("source_type")]
        public string SourceType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("source")]
        public string Source { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("source_path")]
        public string SourcePath { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("fund_type")]
        public string FundType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("fund_type_id")]
        public string FundTypeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction_id")]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction")]
        public string Transaction { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction_type")]
        public string TransactionType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("reference_id")]
        public string ReferenceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("reference_source")]
        public string ReferenceSource { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        // Remove Amount later -- backward compatibility support 
        [JsonProperty("subtotal_amount")]
        public decimal SubtotalAmount { get; set; } = 0;

        [JsonProperty("pay_amount")]
        public decimal PayAmount { get; set; } = 0;

        [JsonProperty("total_pay_amount")]
        public decimal TotalPayAmount { get; set; } = 0;

        [JsonProperty("total_amount")]
        public decimal TotalAmount { get; set; } = 0;

        [JsonProperty("fee_amount")]
        public decimal FeeAmount { get; set; } = 0;

        [JsonProperty("application_fee_amount")]
        public decimal ApplicationFeeAmount { get; set; } = 0;

        [JsonProperty("markup_amount")]
        public decimal MarkupAmount { get; set; } = 0;

        [JsonProperty("tip_amount")]
        public decimal TipAmount { get; set; } = 0;

        [JsonProperty("payer_cover_amount")]
        public bool PayerCoverAmount { get; set; } = false;

        [JsonProperty("tax_amount")]
        public decimal TaxAmount { get; set; } = 0;

        [JsonProperty("rewards_points_used")]
        public long RewardsPointsUsed { get; set; } = 0;

        [JsonProperty("rewards_points_used_amount")]
        public decimal RewardsPointsUsedAmount { get; set; } = 0;

        [JsonProperty("rewards_program")]
        public string RewardsProgram { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("loyalty_offer_id")]
        public string LoyaltyOfferID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("loyalty_discount_code")]
        public string LoyaltyDiscountCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("loyalty_offer_applied_amount")]
        public decimal LoyaltyOfferAppliedAmount { get; set; } = 0;

        [JsonProperty("gift_card_id")]
        public string GiftCardID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("gift_card_used_amount")]
        public decimal GiftCardUsedAmount { get; set; } = 0;

        [JsonProperty("payee_account_type")]
        public string PayeeAccountType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payer_account_type")]
        public string PayerAccountType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction_status")]
        public string TransactionStatus { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("appname")]
        public string AppName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("runway")]
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("sponsor_username")]
        public string SponsorUsername { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("bank_account_charged")]
        public string BankAccountCharged { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("card_charged")]
        public string CardCharged { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("last4")]
        public string Last4 { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("country_code")]
        public string CountryCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("source_reference")]
        public string SourceReference { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("fee_type")]
        public string FeeType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("shipping_amount")]
        public decimal ShippingAmount { get; set; } = 0;

        [JsonProperty("application_fee")]
        public ApplicationFee ApplicationFee { get; set; } = null;

    }
}
