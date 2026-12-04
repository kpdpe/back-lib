using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Journal.Model
{
    public class GetAccountJournalRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("month")]
        public int Month { get; set; } = 1;

        [JsonProperty("year")]
        public int Year { get; set; } = 2019;

        [JsonProperty("start_day")]
        public int StartDay { get; set; } = 0;

        [JsonProperty("end_day")]
        public int EndDay { get; set; } = 0;

        [JsonProperty("use_cache_data")]
        public bool UseCacheData { get; set; } = false;
    }
}
