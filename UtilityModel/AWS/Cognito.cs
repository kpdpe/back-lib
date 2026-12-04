using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model.AWS
{
    public class Cognito
    {
        [JsonProperty("pool_id")]
        public string PoolID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("pool_arn")]
        public string PoolArn { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("fed_pool_id")]
        public string FedPoolID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("custom_domain")]
        public string CustomDomain { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("app_id")]
        public string AppID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("app_secret")]
        public string AppSecret { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
