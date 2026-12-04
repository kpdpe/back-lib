using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Wallet.Model
{
    public class RemoveCashRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("updated_by_account_id")]
        public string UpdatedByAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("amount_to_remove")]
        public decimal Amount { get; set; } = 0;

        [JsonProperty("currency_code")]
        public string CurrencyCode { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
