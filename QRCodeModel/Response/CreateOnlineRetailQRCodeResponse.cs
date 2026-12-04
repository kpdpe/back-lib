using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.QRCode.Model
{
    public class CreateOnlineRetailQRCodeResponse: CreateQRCodeResponse
    {
        [JsonProperty("online_retail_id")]
        public string OnlineRetailID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
