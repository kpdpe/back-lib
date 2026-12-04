using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Notification.Model
{
    public class MessageContent
    {
        [JsonProperty("subject")]
        public string Subject { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("message")]
        public string Message { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("template_name")]
        public string TemplateName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("token_key_values")]
        public Dictionary<string, object>  TokenKeyValues { get; set; } = new Dictionary<string, object>();
    }
}
