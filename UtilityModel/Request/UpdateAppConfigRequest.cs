using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model
{
    public class UpdateAppConfigRequest : LambdaRequest
    {
        [JsonProperty("app_name")]
        public string AppName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("environment")]
        public string Environment { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("settings")]
        public Hashtable Settings { get; set; } = new Hashtable();
    }
}
