using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.QRCode.Model
{
    public class CreateTransactionQRCodeResponse: CreateQRCodeResponse
    {
        [JsonProperty("transaction_qrcode_id")]
        public string TransactionQRCodeID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
