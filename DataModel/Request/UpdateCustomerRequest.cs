using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class UpdateCustomerRequest: LambdaRequest
    {
        // user id
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_name")]
        public string AccountName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_city")]
        public string AccountCity { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_state")]
        public string AccountState { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_postalcode")]
        public string AccountPostalCode { get; set; } = DefaultValue.EMPTY_STRING;

        // organization id
        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        // location id
        [JsonProperty("location_id")]
        public string LocationID { get; set; } = DefaultValue.EMPTY_STRING;

        // dollar value for the rewards points
        [JsonProperty("spent_amount")]
        public decimal SpentAmount { get; set; } = 0;

        // dollar value for the rewards points
        [JsonProperty("rewards_used_amount")]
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

        [JsonProperty("payment_source")]
        public string PaymentSource { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
