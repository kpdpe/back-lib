using System;
using System.Collections.Generic;
using System.Text;

using Newtonsoft.Json;
using ScanPay.Utility.Model;

namespace ScanPay.QRCode.Model
{
    public class CreateCashWithdrawQRCodeResponse: CreateQRCodeResponse
    {
        [JsonProperty("fund_id")]
        public string FundID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
