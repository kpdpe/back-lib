using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Journal.Model
{
    public class GetAccountJournalResponse : LambdaResponse
    {
        [JsonProperty("journal_list")]
        public List<JournalEntry> Entries { get; set; }
    }
}
