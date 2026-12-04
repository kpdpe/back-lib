using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class EmailDeliveryOutcome
    {
        [JsonProperty("sent_email_id")]
        public string SentEmailID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("delivered_count")]
        public long DeliveredCount { get; set; } = 0;

        [JsonProperty("bounced_count")]
        public long BouncedCount { get; set; } = 0;

        [JsonProperty("rejected_count")]
        public long RejectedCount { get; set; } = 0;

        [JsonProperty("complained_count")]
        public long ComplainedCount { get; set; } = 0;

        [JsonProperty("opened_count")]
        public long OpenedCount { get; set; } = 0;

        [JsonProperty("sent_count")]
        public long SentCount { get; set; } = 0;
    }
}
