using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class PickupSchedule
    {
        [JsonProperty("active_class_id")]
        public string ActiveClassID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_name")]
        public string OrganizationName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("class_name")]
        public string ClassName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("class_date")]
        public DateTime? ClassDate { get; set; } = null;

        [JsonProperty("class_time")]
        public DateTime? ClassTime { get; set; } = null;

        [JsonProperty("pickups")]
        public List<Pickup> Pickups { get; set; } = new List<Pickup>();
    }
}
