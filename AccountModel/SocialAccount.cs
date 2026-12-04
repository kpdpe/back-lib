using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Account.Model
{
    public class SocialAccount
    {
        [JsonProperty("account_id")]
        public string ID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_status")]
        public string Status { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("created_on")]
        public DateTime CreatedOn { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("social_id")]
        public string SocialID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("username")]
        public string Username { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("pin")]
        public string Pin { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("pin_digits")]
        public int PinDigits { get; set; } = 0;
    }
}
