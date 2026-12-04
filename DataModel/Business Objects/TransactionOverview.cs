using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;

namespace ScanPay.DataModel.Model
{
    public class TransactionOverview
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("location_id")]
        public string LocationID { get; set; } = DefaultValue.EMPTY_STRING;

        // 01012020 (mmddyyyy)
        [JsonProperty("transact_date")]
        public string TransactDate { get; set; } = DefaultValue.EMPTY_STRING;

        // 1 to 5 (week # in a month)
        [JsonProperty("week")]
        public int Week { get; set; } = 1;

        // 0120 (mmyyyy)
        [JsonProperty("month_year")]
        public string MonthYear { get; set; } = DefaultValue.EMPTY_STRING;

        // 20 (yyyy)
        [JsonProperty("year")]
        public string Year { get; set; } = DefaultValue.EMPTY_STRING;

        // name used for charting support
        [JsonProperty("label")]
        public string Label { get; set; } = "";
    }
}
