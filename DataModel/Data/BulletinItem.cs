using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class BulletinItem
    {
        [JsonProperty("bulletin_type")]
        public string Type { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("bulletin_type_id")]
        public string TypeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("bulletin_data")]
        public string Data { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_name")]
        public string OrganizationName { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
