using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public class SQSSettings
    {
        [JsonProperty("base_queue_url")]
        public string BaseQueueUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("queues")]
        public List<NameValue> Queues { get; set; } = new List<NameValue>();
    }
}
