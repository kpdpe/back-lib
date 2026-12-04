using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Organization.Model
{
    public class DonateRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("frequency")]
        public string Frequency { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("location_id")]
        public string LocationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_id")]
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("processor")]
        public string Processor { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_source")]
        public PaymentSource PaymentSource { get; set; } = new PaymentSource();

        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0;

        [JsonProperty("start_date")]
        public DateTime StartDate { get; set; } = DateTime.UtcNow;

        [JsonProperty("end_date")]
        public DateTime EndDate { get; set; } = DateTime.UtcNow;
    }
}
