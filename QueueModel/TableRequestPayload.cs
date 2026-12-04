using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;

namespace ScanPay.Queue.Model
{
    public class TableRequestPayloadData
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("location_id")]
        public string LocationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("table")]
        public string Table { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("message")]
        public string Message { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
