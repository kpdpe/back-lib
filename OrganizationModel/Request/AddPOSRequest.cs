using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

using ScanPay.Utility.Model;

namespace ScanPay.Organization.Model
{
    public class AddPOSRequest
    {
        [JsonProperty("version")]
        public string Version { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
