using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace ScanPay.QRCode.Model
{
    public class CreateAccountQRCodeRequest: QRCodeRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; }

    }
}
