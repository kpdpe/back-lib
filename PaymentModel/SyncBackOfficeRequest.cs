using Newtonsoft.Json;
using ScanPay.Queue.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Payment.Model
{
    public class SyncBackOfficeRequest 
    {
        [JsonProperty("queue_settings")]
        public QueueSettings Settings { get; set; } = new QueueSettings();

        [JsonProperty("payload")]
        public PaidPayload Payload { get; set; } = new PaidPayload();
    }
}
