using ScanPay.Utility.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace ScanPay.Queue.Model
{
    public class EmailMessagePayloadData
    {
        [JsonProperty("from")]
        public string From { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("to_audience")]
        public Audience ToAudience { get; set; } = new Audience();

        [JsonProperty("cc_list")]
        public Audience CCAudience { get; set; } = new Audience();

        [JsonProperty("bcc_list")]
        public Audience BCCAudience { get; set; } = new Audience();

        [JsonProperty("subject")]
        public string Subject { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("message")]
        public string Message { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("template_id")]
        public string TemplateID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("template_name")]
        public string TemplateName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("key_values")]
        public Hashtable KeyValues { get; set; } = new Hashtable();
    }
}
