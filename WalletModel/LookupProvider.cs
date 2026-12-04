using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Wallet.Model
{
    public class Provider
    {
        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("base_url")]
        public string BaseUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("credentials")]
        public Credentials Credentials { get; set; } = new Credentials();
    }

    public class LookupProvider
    {
        [JsonProperty("provider")]
        public Provider Provider { get; set; } = new Provider();
    }
}
