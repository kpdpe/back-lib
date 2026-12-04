using Newtonsoft.Json;
using System;

namespace ScanPay.Utility.Model
{
    public class LogMessageData 
    {
        [JsonProperty("caption")]
        public string Caption { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("message")]
        public string Message { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
