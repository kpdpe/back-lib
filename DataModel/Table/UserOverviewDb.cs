using Newtonsoft.Json;
using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public class SpendCategory
    {
        // correlate with business type
        [JsonProperty("category")]
        public string Category { get; set; } = SpendType.TypeToString(SpendType.Type.FoodAndDrinks);

        [JsonProperty("spend_amount")]
        public decimal SpendAmount { get; set; } = 0;

        [JsonProperty("transactions")]
        public int Transactions { get; set; } = 0;
    }

    [Alias("UserOverview")]
    public class UserOverviewDb
    {
        [PrimaryKey]
        public string UserOverviewID { get; set; } = DefaultValue.EMPTY_STRING;

        public string UserID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // mmddyyyy
        public string TransactDate { get; set; } = DefaultValue.EMPTY_STRING;

        // 1 to 5 (week # in a month)
        public int Week { get; set; } = 1;

        // 012020 (mmyyyy)
        public string MonthYear { get; set; } = DefaultValue.EMPTY_STRING;

        // 20 (yy)
        public string Year { get; set; } = DefaultValue.EMPTY_STRING;

        // overall spent category
        public List<SpendCategory> SpendCategories { get; set; } = new List<SpendCategory>();

        // overall spent amount
        public decimal SpendAmount { get; set; } = 0;

        // overall send amount 
        public decimal SendAmount { get; set; } = 0;

        // overall request amount 
        public decimal RequestAmount { get; set; } = 0;

        // overall transfer-in amount 
        public decimal TransferInAmount { get; set; } = 0;

        // overall transfer-out amount 
        public decimal TransferOutAmount { get; set; } = 0;

        // track rewards points used
        public long UsedRewardsPoints { get; set; } = 0;

        // dollar value for the rewards points
        public decimal UsedRewardsPointsAmount { get; set; } = 0;

        // dollar value for the loyalty offer
        public decimal UsedDiscountsAmount { get; set; } = 0;

        // dollar value for the giftcard used
        public decimal UsedGiftCardAmount { get; set; } = 0;

        // dollar value for the giftcard purchases
        public decimal BoughtGiftCardAmount { get; set; } = 0;

        // dollar value for the reloadablecard used
        public decimal UsedReloadableCardAmount { get; set; } = 0;

        // dollar value for the reloadablecard purchases
        public decimal LoadReloadableCardAmount { get; set; } = 0;

        public decimal PaidFeeAmount { get; set; } = 0;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

    }
}
