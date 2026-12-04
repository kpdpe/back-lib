using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model.AWS
{
    public class AWSServices
    {
        [JsonProperty("region")]
        public string Region { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
