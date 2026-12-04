using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Queue.Model
{
    public class DeleteAccountPayloadData
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("username")]
        public string Username { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_type")]
        public string AccountType { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
