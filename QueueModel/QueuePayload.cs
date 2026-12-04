using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Queue.Model
{
    public class QueuePayload
    {
        [JsonProperty("queue_name")]
        public string QueueName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("app_name")]
        public string AppName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("runway")]
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payload_data")]
        public string Data { get; set; } = null;

        [JsonProperty("payload_type")]
        public string Type { get; set; } = DefaultValue.EMPTY_STRING;

        // FIFO support
        [JsonProperty("message_group_id")]
        public string MessageGroupId { get; set; } = "";

        [JsonProperty("message_deduplication_id")]
        public string MessageDeduplicationId { get; set; } = "";
    }
}
