using Newtonsoft.Json;
using ScanPay.QRCode.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.QRCode.Model
{
    public class CreateQRCodeResponse: QRCodeResponse
    {
        [JsonProperty("qrcode_data")]
        public string QRCodeData { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("qrcode")]
        public string QRCode { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
