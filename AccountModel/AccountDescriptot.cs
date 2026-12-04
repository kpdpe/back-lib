using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace ScanPay.Account.Model
{
    public class AccountDescriptor
    {
        [JsonProperty("account_id")]
        public string ID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_type")]
        public string Type { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_status")]
        public string Status { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("created_on")]
        public DateTime CreatedOn { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("updated_on")]
        public DateTime UpdatedOn { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("owner")]
        public string Owner { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
