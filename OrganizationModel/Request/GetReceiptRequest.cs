using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

using ScanPay.Utility.Model;

namespace ScanPay.Organization.Model
{
    public class GetReceiptRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("use_cache_data")]
        public bool UseCacheData { get; set; } = false;
    }
}
