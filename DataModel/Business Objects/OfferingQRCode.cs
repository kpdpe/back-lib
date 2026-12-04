using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class OfferingQRCode: QRCode
    {
        [JsonProperty("qrcode_id")]
        public string QRCodeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("location_id")]
        public string LocationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("s3_path")]
        public string S3Path { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("url")]
        public string Url { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
