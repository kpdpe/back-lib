using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ScanPay.QRCode.Model
{
    public class GenerateQRCodeRequest : LambdaRequest
    {
        [JsonPropertyName("low_resolution")]
        public bool LowResolution { get; set; } = false;

        [JsonPropertyName("width")]
        public int Width { get; set; } = 150;

        [JsonPropertyName("height")]
        public int Height { get; set; } = 150;

        [JsonPropertyName("data")]
        public string Data { get; set; } = " ";

        [JsonPropertyName("logo")]
        public string Logo { get; set; } = "";

        [JsonPropertyName("logo_size")]
        public int LogoSize { get; set; } = 20; // 1 to 100

        [JsonPropertyName("ecc_level")]
        public int ECCLevel { get; set; } = 0; // L=0/M=1/Q=2/H=3

        [JsonPropertyName("color")]
        public string HexColor { get; set; } = "";
    }
}
