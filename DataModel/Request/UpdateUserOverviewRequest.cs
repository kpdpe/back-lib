using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;

namespace ScanPay.DataModel.Model
{
    public class UpdateUserOverviewRequest: LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transact_date")]
        public DateTime TransactDate { get; set; } = DefaultValue.UtcNow();

        // overall pay amount
        [JsonProperty("spend_amount")]
        public decimal SpendAmount { get; set; } = 0;

        [JsonProperty("spend_category")]
        public string SpendCategory { get; set; } = DefaultValue.EMPTY_STRING;

        // tip -- overall gratuity
        [JsonProperty("tip_amount")]
        public decimal TipAmount { get; set; } = 0;

        [JsonProperty("payer_cover_amount")]
        public decimal PayerCoverAmount { get; set; } = 0;

        // overall send amount 
        [JsonProperty("send_amount")]
        public decimal SendAmount { get; set; } = 0;

        // overall request amount 
        [JsonProperty("request_amount")]
        public decimal RequestAmount { get; set; } = 0;

        // overall transfer-in amount 
        [JsonProperty("transferin_amount")]
        public decimal TransferInAmount { get; set; } = 0;

        // overall transfer-out amount 
        [JsonProperty("transferout_amount")]
        public decimal TransferOutAmount { get; set; } = 0;

        // track rewards points used
        [JsonProperty("rewards_points_used")]
        public long RewardsPointsUsed { get; set; } = 0;

        // dollar value for the rewards points
        [JsonProperty("rewards_points_used_amount")]
        public decimal RewardsPointsUsedAmount { get; set; } = 0;

        // dollar value for the loyalty offer
        [JsonProperty("discounts_used_amount")]
        public decimal DiscountsUsedAmount { get; set; } = 0;

        // dollar value for the giftcard used
        [JsonProperty("giftcard_used_amount")]
        public decimal GiftCardUsedAmount { get; set; } = 0;

        // dollar value for the giftcard purchases
        [JsonProperty("giftcard_bought_amount")]
        public decimal GiftCardBoughtAmount { get; set; } = 0;

        // dollar value for the reloadablecard used
        [JsonProperty("reloadablecard_used_amount")]
        public decimal ReloadableCardUsedAmount { get; set; } = 0;

        // dollar value for the reloadablecard purchases
        [JsonProperty("reloadablecard_load_amount")]
        public decimal ReloadableCardLoadAmount { get; set; } = 0;

        [JsonProperty("paid_fee_amount")]
        public decimal PaidFeeAmount { get; set; } = 0;
    }
}
