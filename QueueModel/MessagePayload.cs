using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections;
using System.Collections.Generic;

namespace ScanPay.Queue.Model
{
    public class MessagePayloadData
    {
        [JsonProperty("from_account_id")]
        public string FromAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("audience")]
        public Audience Audience { get; set; } = new Audience();

        [JsonProperty("subject")]
        public string Subject { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("message")]
        public string Message { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign")]
        public string Campaign { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("title")]
        public string Title { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("template_id")]
        public string TemplateID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("template_name")]
        public string TemplateName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("key_values")]
        public Hashtable KeyValues { get; set; } = new Hashtable();
    }
}
