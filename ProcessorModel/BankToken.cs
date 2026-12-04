using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Processor.Model
{
    public class BankToken : StripeToken
    {
        [JsonProperty("bank_id")]
        public string BankID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_type")]
        public string AccountType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("bank_name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("bank_account")]
        public BankAccountDetail BankAccount { get; set; } = null;

        [JsonProperty("micro_deposit_verify_type")]
        public string MicroDepositVerifyType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("last_four")]
        public string LastFourDigits { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
