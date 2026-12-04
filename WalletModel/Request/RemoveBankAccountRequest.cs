using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;
using ScanPay.DataModel.Model;

namespace ScanPay.Wallet.Model
{
    public class RemoveBankAccountRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("bank_account_id")]
        public string BankAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("default_payment_source")]
        public WalletPaymentSource DefaultPaymentSource { get; set; } = null;

    }
}
