using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace ScanPay.QRCode.Model
{
    public class CreateReceiptQRCodeRequest: QRCodeRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("location_id")]
        public string LocationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("show_logo")]
        public bool ShowLogo { get; set; } = false;

        [JsonProperty("merchant_id")]
        public string MerchantID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("receipt_detail")]
        public ReceiptDetail Detail { get; set; } = new ReceiptDetail();
    }
}
