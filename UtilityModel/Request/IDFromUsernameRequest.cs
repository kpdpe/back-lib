using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model
{
    public class IDFromUsernameRequest : LambdaRequest
    {
        [JsonProperty("username")]
        public string Username { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
