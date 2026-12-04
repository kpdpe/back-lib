using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class PhoneNumber
    {
        [JsonProperty("country_code")]
        public string CountryCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("dial_code")]
        public string DialCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("number")]
        public string Number { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("digits")]
        public int Digits { get; set; } = 0;

        // includes dial code
        public string GetFullNumber()
        {
            return $"{DialCode}{Number}";
        }
    }
}
