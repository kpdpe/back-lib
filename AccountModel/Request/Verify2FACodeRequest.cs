using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Account.Model
{
    public class Verify2FACodeRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // this is used to set mfa/sms right after phone number has been verified 
        [JsonProperty("access_token")]
        public string AccessToken { get; set; } = DefaultValue.EMPTY_STRING;

        // this is the otp code sent to the user via sms or from authenticator app
        [JsonProperty("code")]
        public string Code { get; set; } = DefaultValue.EMPTY_STRING;

        // when mfa is enforce - mfaresponse will contain the session for continuing the mfa flow -- used after phone number is confirmed
        [JsonProperty("session")]
        public string Session { get; set; } = DefaultValue.EMPTY_STRING;

        // the type of mfa 
        [JsonProperty("mfa_type")]
        public string MFAType { get; set; } = DefaultValue.EMPTY_STRING;

        // username is used to identify the user in the system
        [JsonProperty("username")]
        public string Username { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
