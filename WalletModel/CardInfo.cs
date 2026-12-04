using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Wallet.Model
{
    public class CardInfo
    {
        [JsonProperty("bin")]
        public string Bin { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("bank")]
        public string Bank { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("card")]
        public string Brand { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("type")]
        public string Type { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("level")]
        public string Level { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("country")]
        public string Country { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("countrycode")]
        public string CountryCode { get; set; } = DataModel.Model.CountryCode.TypeToCode(DataModel.Model.CountryCode.Type.US);

        [JsonProperty("website")]
        public string Website { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("phone")]
        public string Phone { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("valid")]
        public bool Valid { get; set; } = false;

    }
}
