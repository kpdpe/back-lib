using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Processor.Model
{
    public class RemoveACHRequest : LambdaRequest
    {
        [JsonProperty("customer_id")]
        public string CustomerID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("bank_account_id")]
        public string BankAccountID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
