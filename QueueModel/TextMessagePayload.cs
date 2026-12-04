using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;

namespace ScanPay.Queue.Model
{
    public class TextMessagePayloadData
    {
        [JsonProperty("audience")]
        public Audience Audience { get; set; } = new Audience();

        [JsonProperty("subject")]
        public string Subject { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("message")]
        public string Message { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
