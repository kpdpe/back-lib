using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Organization.Model
{
    public class POSAttributes
    {
        [JsonProperty("TOTAL")]
        public string Total { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("SUBTOTAL")]
        public string SubTotal { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("TAX")]
        public string Tax { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("TIMESTAMP")]
        public string TimeStamp { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("SERVER")]
        public string Server { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("GUEST")]
        public string Guests { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("TABLE")]
        public string Table { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("CHECK")]
        public string CheckNumber { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("TERMINAL")]
        public string Terminal { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("PAID")]
        public string Paid { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("DUE")]
        public string Due { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
