using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class TicketAttribute
    {
        [JsonProperty("ticket_attribute_id")]
        public string TicketAttributeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("label")]
        public string Label { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("default")]
        public bool Default { get; set; } = false;

        [JsonProperty("max_capacity")]
        public long MaxCapacity { get; set; } = 0;
    }
}
