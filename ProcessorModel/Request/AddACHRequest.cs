using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Processor.Model
{
    public class AddACHRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("public_token")]
        public string PublicToken { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("selected_account_id")]
        public string SelectedAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name_on_account")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("routing_number")]
        public string RoutingNumber { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_number")]
        public string AccountNumber { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("bank_account_type")]
        public string AccountType { get; set; } = BankAccountType.TypeToString(BankAccountType.Type.Individual);

        [JsonProperty("country")]
        public string Country { get; set; } = CountryCode.TypeToCode(CountryCode.Type.US);

        [JsonProperty("currency")]
        public string Currency { get; set; } = CurrencyType.TypeToString(CurrencyType.Type.USD);

        [JsonProperty("account_holder_type")]
        public string AccountHolderType { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
