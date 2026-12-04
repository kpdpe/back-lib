using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class Referral
    {
        // person who did the refer 
        [JsonProperty("referrer_id")]
        public string ReferrerID { get; set; } = DefaultValue.EMPTY_STRING;

        // person who received the referral 
        [JsonProperty("referee_id")]
        public string RefereeID { get; set; } = DefaultValue.EMPTY_STRING;

        // referee name - organization's name  
        [JsonProperty("referee_name")]
        public string RefereeName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("subscription")]
        // subscription - organization's subscription: plan(frequency) 
        public string Subscription { get; set; } = DefaultValue.EMPTY_STRING;

        // referral code 
        [JsonProperty("referral_code")]
        public string ReferralCode { get; set; } = DefaultValue.EMPTY_STRING;

        // referral program 
        [JsonProperty("program_id")]
        public string ProgramID { get; set; } = DefaultValue.EMPTY_STRING;

        // referral program name 
        [JsonProperty("program_name")]
        public string ProgramName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("program_code")]
        public string ProgramCode { get; set; } = DefaultValue.EMPTY_STRING;

        // creation date
        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // last updated
        [JsonProperty("last_update")]
        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
    }
}
