using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Payment.Model
{
    public class GetPaymentSourcesRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_type")]
        public string Type { get; set; } = AccountType.TypeToString(AccountType.Type.User);

    }
}
