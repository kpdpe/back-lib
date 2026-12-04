using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Organization.Model
{
    public class GetLocationTablesRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("locationid")]
        public string LocationID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
