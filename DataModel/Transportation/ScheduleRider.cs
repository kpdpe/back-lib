using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ScheduleRider
    {
        [JsonProperty("schedule_rider_id")]
        public string ScheduleRiderID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("pickup_schedule_id")]
        public string PickupScheduleID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("contact_information")]
        public ContactInformation ContactInfo { get; set; } = null;

        [JsonProperty("pickup_information")]
        public PickupInformation PickupInfo { get; set; } = null;

        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
