using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Account.Model
{
    public class EmailMessageInfo
    {
        [JsonProperty("from_address")]
        public string From { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("to_addresses")]
        public List<string> To { get; set; } = new List<string>();

        [JsonProperty("cc_addresses")]
        public List<string> CC { get; set; } = new List<string>();

        [JsonProperty("bcc_addresses")]
        public List<string> BCC { get; set; } = new List<string>();

        [JsonProperty("subject")]
        public string Subject { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("message")]
        public string Message { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
