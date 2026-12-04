using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;

namespace ScanPay.File.Model
{
    public class GetQRCodeRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("qrcode_id")]
        public string QRCodeID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
