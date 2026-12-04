using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Queue.Model;
using ScanPay.Utility.Model;
using System.Collections;

namespace ScanPay.Notification.Model
{
    public class PushMessageRequest : LambdaRequest
    {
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

        [JsonProperty("key_values")]
        public Hashtable KeyValues { get; set; } = new Hashtable();
    }
}
