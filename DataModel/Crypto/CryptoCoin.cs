using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class CryptoCoin
    {
        [JsonProperty("coin_type")]
        public string Type { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("coin_symbol")]
        public string Symbol { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("coin_font")]
        public string Font { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("coin_font_family")]
        public string FontFamily { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
