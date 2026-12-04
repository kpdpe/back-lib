using Newtonsoft.Json;
using ScanPay.Utility.Model;
using ScanPay.DataModel.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Payment.Model
{
    public class GetRunningTotalRequest
    {
        [JsonProperty("month")]
        public int Month { get; set; } = 0;

        [JsonProperty("year")]
        public int Year { get; set; } = 0;

        [JsonProperty("type")]
        public string Type { get; set; } = TransactionType.TypeToString(TransactionType.Type.NA);
    }
}
