using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.QRCode.Model
{
    public class CreateTableQRCodeResponse: CreateQRCodeResponse
    {
        [JsonProperty("table_qrcode_id")]
        public string TableQRCodeID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
