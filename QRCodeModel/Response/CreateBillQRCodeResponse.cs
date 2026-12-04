using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.QRCode.Model
{
    public class CreateBillQRCodeResponse: CreateQRCodeResponse
    {
        [JsonProperty("bill_id")]
        public string BillID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
