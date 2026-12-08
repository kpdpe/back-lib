using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    /// <summary>
    /// GIVE-2980: outcome of one Send Complete Order Email run. The Lambda
    /// returns this as the endpoint response; the frontend reads sent_count.
    /// </summary>
    public class CompleteOrderEmailResult
    {
        [JsonProperty("sent_count")]
        public int SentCount { get; set; } = 0;

        [JsonProperty("skipped_count")]
        public int SkippedCount { get; set; } = 0;

        [JsonProperty("orders")]
        public List<CompleteOrderEmailOrderResult> Orders { get; set; } = new List<CompleteOrderEmailOrderResult>();
    }

    public class CompleteOrderEmailOrderResult
    {
        [JsonProperty("signup_order_id")]
        public string SignupOrderID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("sent")]
        public bool Sent { get; set; } = false;

        [JsonProperty("reason")]
        public string Reason { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
