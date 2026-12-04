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
    public class Enable2FARequest : LambdaRequest
    {

        [JsonProperty("enable")]
        public bool Enable { get; set; } = true;

        // account id associated to username
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

#if false
        // phone number to confirm -- sms support
        [JsonProperty("phone_number")]
        public string PhoneNumber { get; set; } = DefaultValue.EMPTY_STRING;
#endif

        // from token response after login - totp support
        [JsonProperty("access_token")]
        public string AccessToken { get; set; } = DefaultValue.EMPTY_STRING;

        // SMS or TOTP
        [JsonProperty("mfa_type")]
        public string MFAType { get; set; } = DefaultValue.EMPTY_STRING;

        // SMS or TOTP
        [JsonProperty("preferred_mfa")]
        public string PreferredMFA { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
