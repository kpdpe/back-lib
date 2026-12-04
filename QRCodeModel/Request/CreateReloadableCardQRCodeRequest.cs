using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace ScanPay.QRCode.Model
{
    public class CreateReloadableCardQRCodeRequest: QRCodeRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("purchase_id")]
        public string PurchaseID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
