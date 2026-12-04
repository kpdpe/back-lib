using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;

namespace ScanPay.Queue.Model
{
    public class PaidPayloadData
    {
        [JsonProperty("payer_id")]
        public string PayerID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payee_id")]
        public string PayeeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payee_location_id")]
        public string PayeeLocationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("processor")]
        public string Processor { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("business_category")]
        public string BusinessCategory { get; set; } = DataModel.Model.BusinessCategory.CategoryToString(DataModel.Model.BusinessCategory.Category.ForProfit);

        [JsonProperty("source")]
        public string Source { get; set; } = DefaultValue.EMPTY_STRING;


        [JsonProperty("campaign_id")]
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;


        [JsonProperty("source_id")]
        public string SourceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("source_reference_name")]
        public string SourceReferenceName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("country_code")]
        public string CountryCode { get; set; } = DataModel.Model.CountryCode.TypeToCode(DataModel.Model.CountryCode.Type.US);

        [JsonProperty("currency_code")]
        public string CurrencyCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("amount_paid")]
        public decimal AmountPaid { get; set; } = 0;

        [JsonProperty("tax_amount")]
        public decimal TaxAmount { get; set; } = 0;

        [JsonProperty("tip_amount")]
        public decimal TipAmount { get; set; } = 0;

        [JsonProperty("payer_cover_amount")]
        public decimal PayerCoverAmount { get; set; } = 0;

        [JsonProperty("fee_amount")]
        public decimal FeeAmount { get; set; } = 0;

        [JsonProperty("transaction_id")]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("settlement_id")]
        public string SettlementID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction_type")]
        public string TransactionType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_type")]
        public string PaymentType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_source")]
        public string PaymentSource { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_source_id")]
        public string PaymentSourceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

#if false
        [JsonProperty("my_rewards")]
        public MyRewardsPoints MyRewardsPoints { get; set; } = new MyRewardsPoints();

        [JsonProperty("my_loyalty_offer")]
        public MyLoyaltyOffer MyLoyaltyOffer { get; set; } = new MyLoyaltyOffer();

        [JsonProperty("my_giftcard")]
        public MyGiftCard MyGiftCard { get; set; } = new MyGiftCard();
#endif

        [JsonProperty("retry")]
        public bool Retry { get; set; } = false;

        [JsonProperty("retry_count")]
        public int RetryCount { get; set; } = 0;

        [JsonProperty("transaction_date")]
        public DateTime TransactionDate{ get; set; } = DefaultValue.UtcNow();

        [JsonProperty("fee_structure")]
        public FeeStructure FeeStructure { get; set; } = new FeeStructure();
    }
}
