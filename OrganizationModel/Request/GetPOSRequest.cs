using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

using ScanPay.Utility.Model;

namespace ScanPay.Organization.Model
{
    public class GetPOSRequest
    {
        [JsonProperty("pos_id")]
        public string POSID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
