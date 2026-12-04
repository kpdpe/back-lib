using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Organization.Model
{
    public class UpdatePOSRequest
    {
        [JsonProperty("pos_id")]
        public string POSID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("attributes")]
        public string Attributes { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
