using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Organization.Model
{
    public class Customer
    {
        [JsonProperty("since_date")]
        public DateTime SinceDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("last_visit_date")]
        public DateTime LastVisitDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("last_visit_spend_amount")]
        public decimal LastVisitSpentAmount { get; set; } = 0;

        // total spent 
        [JsonProperty("total_spend_amount")]
        public decimal TotalSpentAmount { get; set; } = 0;

        // number of visits
        [JsonProperty("visits")]
        public long Visits { get; set; } = 0;

        // user id
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // user name
        [JsonProperty("account_name")]
        public string AccountName { get; set; } = DefaultValue.EMPTY_STRING;

        // account city
        [JsonProperty("account_city")]
        public string AccountCity { get; set; } = DefaultValue.EMPTY_STRING;

        // account state
        [JsonProperty("account_state")]
        public string AccountState { get; set; } = DefaultValue.EMPTY_STRING;

        // account zip
        [JsonProperty("account_postalcode")]
        public string AccountPostalCode { get; set; } = DefaultValue.EMPTY_STRING;

        // organization id
        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        // location id
        [JsonProperty("location_id")]
        public string LocationID { get; set; } = DefaultValue.EMPTY_STRING;

        // payment source
        [JsonProperty("source_type")]
        public string SourceType { get; set; } = DefaultValue.EMPTY_STRING;

        // dollar value for the rewards points
        [JsonProperty("rewardspoints_used_amount")]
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
    }
}
