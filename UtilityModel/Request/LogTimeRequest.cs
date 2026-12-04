using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model
{
    public class LogTimeRequest : LambdaRequest
    {
        [JsonProperty("time_data")]
        public LogTimeData? Data { get; set; } = null;
    }
}
