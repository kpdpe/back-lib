using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class TransactionStep
    {
        [JsonProperty("transaction_state")]
        public string TransactionState { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction_status")]
        public string TransactionStatus { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transacted_on")]
        public DateTime TransactedOn { get; set; } = DefaultValue.UtcNow();
    }
}
