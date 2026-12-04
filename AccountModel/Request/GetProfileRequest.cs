using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Account.Model
{
    public class GetProfileRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("use_cache_data")]
        public bool UseCacheData { get; set; } = false;
    }
}
