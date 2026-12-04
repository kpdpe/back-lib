using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Organization.Model
{
    public class Store
    {
        [JsonProperty("store_nunmber")]
        public int StoreNumber { get; set; } = 1;

        [JsonProperty("address")]
        public Address Address { get; set; } = new Address();

        [JsonProperty("status")]
        public string Status { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("pos")]
        public string POS { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
