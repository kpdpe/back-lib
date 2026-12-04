using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.QRCode.Model
{
    public class CreateGiftCardQRCodeResponse: CreateQRCodeResponse
    {
        [JsonProperty("qrcode_id")]
        public string QRCodeID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
