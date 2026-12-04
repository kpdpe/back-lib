using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class Personalization
    {
        // <name, CustomizeNotificationEmail>
        [JsonProperty("personalization_id")]
        public string PersonalizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("type")]
        public string Type { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("data")]
        public string Data { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
