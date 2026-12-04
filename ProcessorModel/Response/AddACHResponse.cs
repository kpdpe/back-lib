using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Processor.Model
{
    public class AddACHResponse : LambdaResponse
    {
        [JsonProperty("bank_name")]
        public string BankName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("last_4")]
        public string Last4 { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("bank_account_id")]
        public string BankAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("customer_id")]
        public string CustomerID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("access_token")]
        public string AccessToken { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("bank_account_token")]
        public string BankToken { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_type")]
        public string AccountType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("processor_name")]
        public string ProcessorName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("processor_id")]
        public string ProcessorID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("country")]
        public string Country { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("currency")]
        public string Currency { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("balance")]
        public decimal Balance { get; set; } = 0;

        [JsonProperty("account_holder_type")]
        public string AccountHolderType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_method_id")]
        public string PaymentMethodID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_intent_id")]
        public string PaymentIntentID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
