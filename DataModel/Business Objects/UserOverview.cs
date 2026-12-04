using Newtonsoft.Json;

namespace ScanPay.DataModel.Model
{
    public class UserOverview: TransactionOverview
    {
        [JsonProperty("spend_amount")]
        public decimal SpendAmount { get; set; } = 0;

        // tip -- overall gratuity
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
        public long RewardsPointsUsed { get; set; } = 0;

        // dollar value for the rewards points
        [JsonProperty("rewards_points_used_amount")]
        public decimal RewardsPointsUsedAmount { get; set; } = 0;

        // dollar value for the loyalty offer
        [JsonProperty("discounts_used_amount")]
        public decimal UsedDiscountsAmount { get; set; } = 0;

        // dollar value for the giftcard used
        [JsonProperty("giftcard_used_amount")]
        public decimal GiftCardUsedAmount { get; set; } = 0;

        // dollar value for the giftcard purchases
        [JsonProperty("giftcard_bought_amount")]
        public decimal GiftCardBoughtAmount { get; set; } = 0;

        // dollar value for the reloadablecard used
        [JsonProperty("reloadable_used_amount")]
        public decimal ReloadableCardUsedAmount { get; set; } = 0;

        // dollar value for the reloadablecard purchases
        [JsonProperty("reloadable_load_amount")]
        public decimal ReloadableCardLoadAmount { get; set; } = 0;

    }
}
