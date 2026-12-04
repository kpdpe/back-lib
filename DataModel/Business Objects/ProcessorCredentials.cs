using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class ProcessorCredentials: Credentials
    {
        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("phrase")]
        public string Phrase { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("environment")]
        public string Environment { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
