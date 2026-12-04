using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class ReceiptRequest
    {
        [JsonProperty("receiptrequest_id")]
        public string ReceiptRequestID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("merchant")]
        public string Merchant { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("requested_date_time")]
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("table")]
        public string Table { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("receipt_id")]
        public string ReceiptID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("location_id")]
        public string LocationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status")]
        public string Status { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
