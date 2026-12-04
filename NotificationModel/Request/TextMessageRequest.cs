using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;

namespace ScanPay.Notification.Model
{
    public class TextMessageRequest : LambdaRequest
    {
        [JsonProperty("phone_number")]
        public string PhoneNumber { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("subject")]
        public string Subject { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("message")]
        public string Message { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
