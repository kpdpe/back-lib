using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class ReceiptSource
    {
        [JsonProperty("merchant_id")]
        public string MerchantID { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class ReceiptAttributes
    {
        [JsonProperty("tax")]
        public decimal Tax { get; set; } = 0;

        [JsonProperty("subtotal")]
        public decimal Subtotal { get; set; } = 0;

        [JsonProperty("total")]
        public decimal Total { get; set; } = 0;
    }

    public class ReceiptDetail
    {
        [JsonProperty("source")]
        public ReceiptSource Source { get; set; } = new ReceiptSource();

        [JsonProperty("attributes")]
        public ReceiptAttributes Attributes { get; set; } = new ReceiptAttributes();
    }
}
