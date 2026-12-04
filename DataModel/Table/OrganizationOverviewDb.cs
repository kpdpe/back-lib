using Newtonsoft.Json;
using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class HourlySale
    {
        // 0 - 23 ==> 24 hours 
        [JsonProperty("hour")]
        public int Hour { get; set; } = 0;

        [JsonProperty("label")]
        public string Label { get; set; } = "";

        [JsonProperty("sales_amount")]
        public decimal SalesAmount { get; set; } = 0;

        [JsonProperty("tip_amount")]
        public decimal TipAmount { get; set; } = 0;
        
        [JsonProperty("transactions")]
        public int Transactions { get; set; } = 0;
    }

    [Alias("OrganizationOverview")]
    public class OrganizationOverviewDb
    {
        [PrimaryKey]
        public string OverviewID { get; set; } = DefaultValue.EMPTY_STRING;

        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        public string LocationID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // mmddyyyy
        public string TransactDate { get; set; } = DefaultValue.EMPTY_STRING;

        // 1 to 5 (week # in a month)
        public int Week { get; set; } = 1;

        // 012020 (mmyyyy)
        public string MonthYear { get; set; } = DefaultValue.EMPTY_STRING;

        // 2020 (yyyy)
        public string Year { get; set; } = DefaultValue.EMPTY_STRING;

        // overall sales amount for the day
        public List<HourlySale> HourlySales { get; set; } = new List<HourlySale>();

        // overall number of transactions for the day
        public int Transactions { get; set; } = 0;

        // overall sales amount for the day
        public decimal SalesAmount { get; set; } = 0;

        // tip -- support for service sector
        public decimal CollectedTipsAmount { get; set; } = 0;

        // tax -- support for uncle same
        public decimal CollectedTaxAmount { get; set; } = 0;

        // fee -- support for ScanPay 
        public decimal PaidTransactionFeeAmount { get; set; } = 0;

        // track rewards points used
        public long ClaimedRewardsPoints { get; set; } = 0;

        // dollar value for the rewards points
        public decimal ClaimedRewardsPointsAmount { get; set; } = 0;

        // dollar value for the loyalty offer
        public decimal ClaimedDiscountsAmount { get; set; } = 0;

        // dollar value for the giftcard used
        public decimal ClaimedGiftCardAmount { get; set; } = 0;

        // dollar value for the reloadablecard used
        public decimal ClaimedReloadableCardAmount { get; set; } = 0;

        // dollar value for the reloadablecard purchases
        public decimal LoadReloadableCardAmount { get; set; } = 0;

        // dollar amount of giftcards sold
        public decimal SoldGiftCardAmount { get; set; } = 0;

        // refund amount
        public decimal RefundedAmount { get; set; } = 0;

        // donation received
        public decimal ReceivedDonationAmount { get; set; } = 0;

        // offering received
        public decimal ReceivedGivingAmount { get; set; } = 0;

        // transfer in 
        public decimal TransferInAmount { get; set; } = 0;

        // transfer out
        public decimal TransferOutAmount { get; set; } = 0;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

    }
}
