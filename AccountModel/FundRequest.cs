using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Account.Model
{
    public class FundRequest
    {
        [JsonProperty("requestor_id")]
        public string RequestorID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("requestor")]
        public string Requestor { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("fund_id")]
        public string FundID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("requested_date")]
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0;

        [JsonProperty("note")]
        public string Note { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status")]
        public string Status { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
