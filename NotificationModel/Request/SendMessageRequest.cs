using Amazon.SimpleEmailV2.Model;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Notification.Model
{
    public class SendMessageRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("from_account_id")]
        public string FromAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("subject")]
        public string Subject { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("message")]
        public string Message { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("template_name")]
        public string TemplateName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("token_key_values")]
        public Dictionary<string, object> TokenKeyValues { get; set; } = new Dictionary<string, object>();

        [JsonProperty("message_tags")]
        public List<MessageTag> Tags { get; set; } = new List<MessageTag>();

        [JsonProperty("as_html")]
        public bool AsHtml { get; set; } = false;
    }
}
