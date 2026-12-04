using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model
{
    public class LogMessageRequest : LambdaRequest
    {
        [JsonProperty("device_detail")]
        public DeviceDetail? DeviceDetail { get; set; } = null;

        [JsonProperty("message_data")]
        public LogMessageData? Data { get; set; } = null;
    }
}
