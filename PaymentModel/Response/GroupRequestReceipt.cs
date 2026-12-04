using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Payment.Model
{
    public class GroupRequestReceipt : LambdaResponse
    {
        [JsonProperty("account_id")]
        public string RequestorID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("requestee_account_ids")]
        public List<string> RequesteeIDs { get; set; } = new List<string>();

        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0;

        [JsonProperty("reference_id")]
        public string ReferenceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("reference_file")]
        public string ReferenceFile { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("note")]
        public string Note { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
