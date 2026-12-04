using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class OrganizationOverview: TransactionOverview
    {
        [JsonProperty("sales_amount")]
        public decimal SalesAmount { get; set; } = 0;

        // tip -- support for service sector
        [JsonProperty("tips_amount")]
        public decimal CollectedTipsAmount { get; set; } = 0;

        // tax -- support for uncle same
        [JsonProperty("tax_amount")]
        public decimal CollectedTaxAmount { get; set; } = 0;

        // fee -- support for ScanPay 
        [JsonProperty("fee_amount")]
        public decimal PaidTransactionFeeAmount { get; set; } = 0;

        // track rewards points used
        [JsonProperty("rewards_points")]
        public long ClaimedRewardsPoints { get; set; } = 0;

        // dollar value for the rewards points
        [JsonProperty("rewards_points_amount")]
        public decimal ClaimedRewardsPointsAmount { get; set; } = 0;

        // dollar value for the loyalty offer
        [JsonProperty("discounts_amount")]
        public decimal ClaimedDiscountsAmount { get; set; } = 0;

        // dollar value for the giftcard used
        [JsonProperty("giftcard_amount")]
        public decimal ClaimedGiftCardAmount { get; set; } = 0;

        // dollar value for the giftcard purchases
        [JsonProperty("sold_giftcard_amount")]
        public decimal SoldGiftCardAmount { get; set; } = 0;

        // dollar value for the reloadablecard used
        [JsonProperty("reloadable_amount")]
        public decimal ClaimedReloadableCardAmount { get; set; } = 0;

        // dollar value for the reloadablecard purchases
        [JsonProperty("load_reloadable_amount")]
        public decimal LoadReloadableCardAmount { get; set; } = 0;

        // donation received
        [JsonProperty("donation_amount")]
        public decimal ReceivedDonationAmount { get; set; } = 0;

        // offering received
        [JsonProperty("giving_amount")]
        public decimal ReceivedGivingAmount { get; set; } = 0;

        // refund amount
        [JsonProperty("refunded_amount")]
        public decimal RefundedAmount { get; set; } = 0;

        // refund amount
        [JsonProperty("transferin_amount")]
        public decimal TransferInAmount { get; set; } = 0;

        // refund amount
        [JsonProperty("transferout_amount")]
        public decimal TransferOutAmount { get; set; } = 0;

        [JsonProperty("transactions")]
        public int Transactions { get; set; } = 0;
    }
}
