using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;

namespace ScanPay.Queue.Model
{
    public class UploadReceiptTextPayloadData
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("receipt_id")]
        public string ReceiptID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("merchant_id")]
        public string MerchantID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("location_id")]
        public string LocationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("file_content")]
        public string FileContent { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
