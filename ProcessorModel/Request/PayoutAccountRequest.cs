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
    public class PayoutAccountRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("currency")]
        public string Currency { get; set; } = CurrencyType.TypeToString(CurrencyType.Type.USD).ToLower().Trim();

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0M;

        [JsonProperty("processor")]
        public string Processor { get; set; } = ProcessorType.TypeToString(ProcessorType.Type.Stripe);

        [JsonProperty("transaction_type")]
        public string TransactionType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transaction_type_id")]
        public string TransactionTypeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transfer_type")]
        public string TransferType { get; set; } = EntryType.TypeToString(EntryType.Type.Credit);

        [JsonProperty("charge_id")]
        public string ChargeID { get; set; } = DefaultValue.EMPTY_STRING;

        // a pass through id... example - schedule payment id
        [JsonProperty("reference_id")]
        public string ReferenceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("idempotency_key")]
        public string IdempotencyKey { get; set; } = DefaultValue.EMPTY_STRING;


    }
}
