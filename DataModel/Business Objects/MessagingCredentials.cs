using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class MessagingCredentials: Credentials
    {
        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("chat_service_id")]
        public string ChatServiceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("push_service_id")]
        public string PushServiceID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
