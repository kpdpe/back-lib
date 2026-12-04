using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Account.Model
{
    public class Message
    {
        [JsonProperty("message_id")]
        public string MessageID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("from_account_id")]
        public string FromAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("from_account_name")]
        public string FromAccountName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("subject")]
        public string Subject { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("message_content")]
        public string MessageContent { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("status")]
        public string Status { get; set; } = DefaultValue.EMPTY_STRING;

#if true
        [JsonProperty("template_name")]
        public string TemplateName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("template_type")]
        public string TemplateType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("token_key_values")]
        public Dictionary<string, object> TokenKeyValues { get; set; } = new Dictionary<string, object>();
#endif
    }
}
