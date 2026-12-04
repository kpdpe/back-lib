using Newtonsoft.Json;
using ScanPay.Queue.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Payment.Model
{
    public class AddRunningTotalRequest
    {
        [JsonProperty("paid_payload")]
        public QueuePayload Payload { get; set; } = null;
    }
}
