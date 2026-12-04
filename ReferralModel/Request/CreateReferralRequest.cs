using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Referral.Model
{
    public class CreateReferralRequest : LambdaRequest
    {
        // account_id - who did the refer 
        [JsonProperty("referrer_id")]
        public string ReferrerID { get; set; } = DefaultValue.EMPTY_STRING;

        // account_id - who received the referral 
        [JsonProperty("referee_id")]
        public string RefereeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("referee_name")]
        public string RefereeName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("referee_subscription")]
        public string RefereeSubscription { get; set; } = DefaultValue.EMPTY_STRING;

        // referral code of the referrer account  
        [JsonProperty("referral_code")]
        public string ReferralCode { get; set; } = DefaultValue.EMPTY_STRING;

        // referral program id 
        [JsonProperty("program_id")]
        public string ProgramID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
