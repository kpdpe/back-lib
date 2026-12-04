using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Payment.Model
{
    public class TransactionDetails
    {
        [JsonProperty("source")]
        public string Source { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status")]
        public string Status { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("Settlement_id")]
        public string SettlementID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction_id")]
        public string TransactionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("details")]
        public string Details { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction_qrcode")]
        public string QRCode { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
