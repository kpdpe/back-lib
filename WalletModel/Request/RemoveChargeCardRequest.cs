using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Wallet.Model
{
    public class RemoveChargeCardRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("card_id")]
        public string CardID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("default_payment_source")]
        public WalletPaymentSource DefaultPaymentSource { get; set; } = null;
    }
}
