using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class UpdateOrganizationOverviewRequest: LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("location_id")]
        public string LocationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transact_date")]
        public DateTime TransactDate { get; set; } = DefaultValue.UtcNow();

        // overall amount
        [JsonProperty("sales_amount")]
        public decimal SalesAmount { get; set; } = 0;

        // tip -- support for service sector
        [JsonProperty("tip_amount")]
        public decimal TipAmount { get; set; } = 0;

        // tax -- support for uncle same
        [JsonProperty("payer_cover_amount")]
        public decimal PayerCoverAmount { get; set; } = 0;

        [JsonProperty("tax_amount")]
        public decimal TaxAmount { get; set; } = 0;

        // fee -- support for ScanPay 
        [JsonProperty("fee_amount")]
        public decimal FeeAmount { get; set; } = 0;

        // track rewards points used
        [JsonProperty("rewards_points_claimed")]
        public long RewardsPointsClaimed { get; set; } = 0;

        // dollar value for the rewards points
        [JsonProperty("rewards_points_claimed_amount")]
        public decimal RewardsPointsClaimedAmount { get; set; } = 0;

        // dollar value for the discount offer
        [JsonProperty("discounts_claimed_amount")]
        public decimal DiscountsClaimedAmount { get; set; } = 0;

        // dollar value for the giftcard used
        [JsonProperty("giftcard_claimed_amount")]
        public decimal GiftCardClaimedAmount { get; set; } = 0;

        // dollar value for the giftcard purchases
        [JsonProperty("giftcard_sold_amount")]
        public decimal GiftCardSoldAmount { get; set; } = 0;

        // dollar value for the reloadablecard used
        [JsonProperty("reloadablecard_claimed_amount")]
        public decimal ReloadableCardClaimedAmount { get; set; } = 0;

        // dollar value for the reloadablecard purchases
        [JsonProperty("reloadablecard_load_amount")]
        public decimal ReloadableCardLoadAmount { get; set; } = 0;

        // dollar value for the reloadablecard purchases
        [JsonProperty("offering_received_amount")]
        public decimal OfferingReceivedAmount { get; set; } = 0;

        [JsonProperty("donation_received_amount")]
        public decimal DonationReceivedAmount { get; set; } = 0;

        [JsonProperty("transferin_amount")]
        public decimal TransferInAmount { get; set; } = 0;

        [JsonProperty("transferout_amount")]
        public decimal TransferOutAmount { get; set; } = 0;
    }
}
