using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class TableQRCode: QRCode
    {
        [JsonProperty("location_id")]
        public string LocationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("qrcode_id")]
        public string QRCodeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("seatings")]
        public int Seatings { get; set; } = 1;

        [JsonProperty("s3_path")]
        public string S3Path { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("url")]
        public string Url { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
