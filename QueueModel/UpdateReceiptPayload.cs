using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;

namespace ScanPay.Queue.Model
{
    public class UpdateReceiptPayloadData
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("receipt_id")]
        public string ReceiptID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("data_file")]
        public string DataFile { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("image_file")]
        public string ImageFile { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
