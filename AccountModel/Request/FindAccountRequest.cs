using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Account.Model
{
    public class FindAccountRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("username")]
        public string Username { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
