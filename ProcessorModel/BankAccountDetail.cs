using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Processor.Model
{
    public class BankAccountDetail
    {
        // name of the bank
        [JsonProperty("bank_name")]
        public string BankName { get; set; } = DefaultValue.EMPTY_STRING;

        // last four digits of the bank account
        [JsonProperty("last_four_digits")]
        public string LastFourDigits { get; set; } = DefaultValue.EMPTY_STRING;

        // can be individual or business
        [JsonProperty("account_type")]
        public string AccountType { get; set; } = BankAccountType.TypeToString(BankAccountType.Type.Individual);

        // roting number of the bank
        [JsonProperty("routing_number")]
        public string RoutingNumber { get; set; } = DefaultValue.EMPTY_STRING;

        // wire routing number
        [JsonProperty("wire_routing")]
        public string WireRouting { get; set; } = DefaultValue.EMPTY_STRING;

        // account number of the bank
        [JsonProperty("account_number")]
        public string AccountNumber { get; set; } = DefaultValue.EMPTY_STRING;

        // payer account id 
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        // payer email
        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        // holder name
        [JsonProperty("name_on_account")]
        public string HolderName { get; set; } = DefaultValue.EMPTY_STRING;

        // holder name
        [JsonProperty("type_of_account")]
        public string HolderType { get; set; } = BankAccountType.TypeToString(BankAccountType.Type.Checking)    ;

        // payment source id
        [JsonProperty("bank_id")]
        public string BankID { get; set; } = DefaultValue.EMPTY_STRING;

        // client secret for verification
        [JsonProperty("client_secret")]
        public string ClientSecret { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("micro_deposit_verify_type")]
        public string MicroDepositVerifyType { get; set; } = DefaultValue.EMPTY_STRING;

        // payment method id 
        [JsonProperty("payment_method_id")]
        public string PaymentMethodID { get; set; } = DefaultValue.EMPTY_STRING;

        // status of the bank account
        [JsonProperty("status_state")]
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Ready);
    }

    public class BankPaymentSource : BankAccountDetail
    {
        [JsonProperty("financial_connection_id")]
        public string FinancialConnectionID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payment_intent_id")]
        public string PaymentIntentID { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
