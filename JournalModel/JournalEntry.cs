using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Journal.Model
{
    public class JournalEntry
    {
        [JsonProperty("journal_id")]
        public string JournalID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // unique id of the user -- customer or merchant/organization
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // unique id of the user -- customer or merchant/organization
        [JsonProperty("account_name")]
        public string AccountName { get; set; } = DefaultValue.EMPTY_STRING;

        // user or merchant/organization
        [JsonProperty("account_type")]
        public string AccountType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("month")]
        public string Month { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("source_reference")]
        public string SourceReference { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("source_reference_type")]
        public string SourceReferenceType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("source_reference_id")]
        public string SourceReferenceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("source_reference_account_id")]
        public string SourceReferenceAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("source_reference_account_name")]
        public string SourceReferenceAccountName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("source_reference_account_type")]
        public string SourceReferenceAccountType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("source_reference_path")]
        public string SourceReferencePath { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("wallet_id")]
        public string WalletID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction_id")]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction")]
        public string Transaction { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("entry_type")]
        public string EntryType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("x_reference_id")]
        public string xReferenceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("fund_type")]
        public string FundType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("fund_type_id")]
        public string FundTypeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("total_pay_amount")]
        public decimal TotalPayAmount { get; set; } = 0;

        [JsonProperty("pay_amount")]
        public decimal PayAmount { get; set; } = 0;

        [JsonProperty("total_amount")]
        public decimal TotalAmount { get; set; } = 0;

        [JsonProperty("tip_amount")]
        public decimal TipAmount { get; set; } = 0;

        [JsonProperty("payer_cover_amount")]
        public bool PayerCoverAmount { get; set; } = false;

        [JsonProperty("tax_amount")]
        public decimal TaxAmount { get; set; } = 0;

        [JsonProperty("fee_amount")]
        public decimal FeeAmount { get; set; } = 0;

        [JsonProperty("subtotal_amount")]
        public decimal SubtotalAmount { get; set; } = 0;

        [JsonProperty("rewards_id")]
        public string RewardsID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("rewards_program")]
        public string RewardsProgram { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("rewards_points_used")]
        public long RewardsPointsUsed { get; set; } = 0;

        [JsonProperty("rewards_points_used_amount")]
        public decimal RewardsPointsUsedAmount { get; set; } = 0;

        [JsonProperty("loyalty_id")]
        public string LoyaltyID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("loyalty_discount_code")]
        public string LoyaltyDiscountCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("loyalty_offer_applied_amount")]
        public decimal LoyaltyOfferAppliedAmount { get; set; } = 0;

        [JsonProperty("gift_card_id")]
        public string GiftCardID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("gift_card_used_amount")]
        public decimal GiftCardUsedAmount { get; set; } = 0;

        [JsonProperty("status")]
        public string Status { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("country_code")]
        public string CountryCode { get; set; } = DefaultValue.EMPTY_STRING;

        // private = see self transactions, friends = friends can see your transactions, public = everyone can see your transactions
        [JsonProperty("privacy_level")]
        public string PrivacyLevel { get; set; } = DefaultValue.EMPTY_STRING;

        // ID of fee journal
        [JsonProperty("fee_journal_id")]
        public string FeeJournalID { get; set; } = DefaultValue.EMPTY_STRING;

        // ID of settlement journalID
        [JsonProperty("settlement_journal_id")]
        public string SettlementJournalID { get; set; } = DefaultValue.EMPTY_STRING;

        // Date of settlement
        [JsonProperty("settlement_date")]
        public DateTime SettlementDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("application_fee")]
        public ApplicationFee ApplicationFee { get; set; } = null;

    }
}
