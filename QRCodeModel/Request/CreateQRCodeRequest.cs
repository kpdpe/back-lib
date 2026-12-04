using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace ScanPay.QRCode.Model
{
    public class CreateQRCodeRequest: QRCodeRequest
    {
        [JsonProperty("data")]
        public string Data { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
