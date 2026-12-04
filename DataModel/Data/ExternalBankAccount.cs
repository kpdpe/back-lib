using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ExternalBankAccount
    {
        [JsonProperty("id")]
        public string BankAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_holder_name")]
        public string AccountHolderName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_holder_type")]
        public string AccountHolderType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("bank_name")]
        public string BankName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("country")]
        public string Country { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("currency")]
        public string Currency { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("last4")]
        public string Last4 { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("routing_number")]
        public string RoutingNumber { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status")]
        public string Status { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("default")]
        public bool Default { get; set; } = false;
    }
}
