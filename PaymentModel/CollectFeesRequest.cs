using Newtonsoft.Json;
using ScanPay.Queue.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Payment.Model
{
    public class CollectFeesRequest
    {
        [JsonProperty("paid_payload")]
        public PaidPayload Payload { get; set; } = new PaidPayload();
    }
}
