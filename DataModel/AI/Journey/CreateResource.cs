using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class AICreatedResource
    {
        [JsonProperty("resource_id")]
        public string ResourceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("resource_name")]
        public string ResourceName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("resource_type")]
        public string ResourceType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("resource_url")]
        public string ResourceUrl { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
