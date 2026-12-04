using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;
using ScanPay.DataModel.Model;

namespace ScanPay.Wallet.Model
{
    public class AddBankAccountRequest : LambdaRequest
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

        [JsonProperty("default_payment_source")]
        public WalletPaymentSource DefaultPaymentSource { get; set; } = null;

        [JsonProperty("account_holder_type")]
        public string AccountHolderType { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
