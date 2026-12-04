using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace ScanPay.QRCode.Model
{
    public class CreateOnlineRetailQRCodeRequest: QRCodeRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("location_id")]
        public string LocationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("online_retail_detail")]
        public OnlineRetailDetail Detail { get; set; } = new OnlineRetailDetail();
    }
}
