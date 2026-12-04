using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.QRCode.Model
{
    public class QRCodeRequest : LambdaRequest
    {
        [JsonProperty("width")]
        public int Width { get; set; } = 100;

        [JsonProperty("hex_color")]
        public string HexColor { get; set; } = "#212121";

        [JsonProperty("height")]
        public int Height { get; set; } = 100;
    }
}
