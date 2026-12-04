using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.QRCode.Model
{
    public class CreateCashDepositQRCodeResponse: CreateQRCodeResponse
    {
        [JsonProperty("fund_id")]
        public string FundID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
