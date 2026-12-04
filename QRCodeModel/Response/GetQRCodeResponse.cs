using Newtonsoft.Json;
using ScanPay.QRCode.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.QRCode.Model
{
    public class GetQRCodeResponse: QRCodeResponse
    {
        [JsonProperty("qrcode_id")]
        public string QRCodeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("width")]
        public int Width { get; set; } = 0;

        [JsonProperty("height")]
        public int Height { get; set; } = 0;

        [JsonProperty("hex_color")]
        public string HexColor { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
