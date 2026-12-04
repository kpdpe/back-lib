using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model.AWS
{
    public class AccountCredentials
    {
        [JsonProperty("account_number")]
        public string AccountNumber { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("access_key")]
        public string Key { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("access_secret")]
        public string Secret { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
