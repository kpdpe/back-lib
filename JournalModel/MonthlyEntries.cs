using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Journal.Model
{
    public class MonthlyEntries
    {
        [JsonProperty("month")]
        public int Month { get; set; } = 1;

        [JsonProperty("year")]
        public int Year { get; set; } = 2019;

        [JsonProperty("entries")]
        public List<JournalEntry> Entries { get; set; } = new List<JournalEntry>();
    }
}
