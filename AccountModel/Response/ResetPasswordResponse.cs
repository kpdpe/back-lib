using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Account.Model
{
    public class ResetPasswordResponse : LambdaResponse
    {
        [JsonProperty("username")]
        public string Username { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email_verified")]
        public bool EmailVerified { get; set; } = false;

        [JsonProperty("code_sent")]
        public bool CodeSent { get; set; } = false;
    }
}
