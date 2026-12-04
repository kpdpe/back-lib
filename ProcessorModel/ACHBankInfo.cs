using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Processor.Model
{
    public class ACHBankInfo
    {
        [JsonProperty("name_on_account")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_type")]
        public string AccountType { get; set; } = BankAccountType.TypeToString(BankAccountType.Type.Individual);

        [JsonProperty("routing_number")]
        public string RoutingNumber { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_number")]
        public string AccountNumber { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
