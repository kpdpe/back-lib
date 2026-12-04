using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class WebhookSetting
    {
        [JsonProperty("webhook_url")]
        public string WebhookUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("webhook_secret")]
        public string WebhookSecret { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
