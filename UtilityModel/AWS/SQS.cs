using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model.AWS
{
    public class SQS
    {
        [JsonProperty("base_queue_url")]
        public string BaseQueueUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("region_url")]
        public string RegionUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("queues")]
        public Hashtable Queues { get; set; } = new Hashtable();
    }
}
