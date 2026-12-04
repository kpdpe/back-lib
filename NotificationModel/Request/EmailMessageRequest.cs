using Amazon.SimpleEmailV2.Model;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using ServiceStack.Aws.Sqs;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Notification.Model
{
    public class Attachment
    {
        [JsonProperty("filename")]
        public string Filename { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("content")]
        public byte[] Content { get; set; } = null;
    }

    public class EmailMessageRequest : LambdaRequest
    {
        [JsonProperty("from_address")]
        public string From { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("to_addresses")]
        public List<string> To { get; set; } = new List<string>();

        [JsonProperty("cc_addresses")]
        public List<string> CC { get; set; } = new List<string>();

        [JsonProperty("bcc_addresses")]
        public List<string> BCC { get; set; } = new List<string>();

        [JsonProperty("subject")]
        public string Subject { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("message")]
        public string Message { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("template_name")]
        public string TemplateName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("template_id")]
        public string TemplateID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("token_key_values")]
        public Dictionary<string, object> TokenKeyValues { get; set; } = new Dictionary<string, object>();

        [JsonProperty("message_tags")]
        public List<MessageTag> Tags { get; set; } = new List<MessageTag>();

        [JsonProperty("as_html")]
        public bool AsHtml { get; set; } = false;

        [JsonProperty("attachment")]
        public Attachment Attachment { get; set; } = null;

    }
}
