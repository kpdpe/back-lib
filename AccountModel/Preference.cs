using System;
using System.Collections.Generic;
using System.Text;

using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;

namespace ScanPay.Account.Model
{
    public class Preference 
    {
        // 4 to 6 digits
        [JsonProperty("pin_digits")]
        public int PinDigits { get; set; } = 4;

        [JsonProperty("currency")]
        public string Currency { get; set; } = CurrencyType.TypeToString(CurrencyType.Type.USD);

        [JsonProperty("time_zone")]
        public string TimeZone { get; set; } = DefaultValue.EMPTY_STRING;
    }
}