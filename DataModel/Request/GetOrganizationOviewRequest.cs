using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class GetOrganizationOverviewRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("location_id")]
        public string LocationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("overview_cycle")]
        public string Cycle { get; set; } = OverviewCycle.TypeToString(OverviewCycle.Type.Daily);

        // year (yy) for yearly cycle request -- if specified, otherwise - current year
        [JsonProperty("year")]
        public string Year { get; set; } = DefaultValue.EMPTY_STRING;

        // monthyear (mmyy) for monthly cycle request -- if specified, otherwise - current month
        [JsonProperty("month_year")]
        public string MonthYear { get; set; } = DefaultValue.EMPTY_STRING;

        // date (mmddyy) for daily cycle request -- if specified, otherwise - current date
        [JsonProperty("date")]
        public string Date { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
