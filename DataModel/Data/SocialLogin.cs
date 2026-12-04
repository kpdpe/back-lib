using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class SocialLogin
    {
        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("app_id")]
        public string AppID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("app_secret")]
        public string AppSecret { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
