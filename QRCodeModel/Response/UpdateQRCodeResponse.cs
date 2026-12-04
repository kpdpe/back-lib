using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.QRCode.Model
{
    public class UpdateQRCodeResponse : LambdaResponse
    {
        [JsonProperty("qrcode_id")]
        public string QRCodeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("qrcode")]
        public string QRCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("s3_path")]
        public string S3Path { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("url")]
        public string Url { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
