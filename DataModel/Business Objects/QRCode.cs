using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class QRCode
    {
        [JsonProperty("hex_color")]
        public string HexColor { get; set; } = "";

        [JsonProperty("width")]
        public int Width { get; set; } = 0;

        [JsonProperty("height")]
        public int Height { get; set; } = 0;
    }
}
