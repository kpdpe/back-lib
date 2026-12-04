using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model
{
    public class GetPasswordRequest
    {
        // social login, coin pocket, etc.
        [JsonProperty("password_type")]
        public string Type { get; set; } = "";

        // data separated by pipe character '|'
        [JsonProperty("password_data")]
        public string Data { get; set; } = "";
    }
}
