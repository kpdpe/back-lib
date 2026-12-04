using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Journal.Model
{
    public class GetInvestmentJournalByIDRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("funding_id")]
        public string FundingID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
