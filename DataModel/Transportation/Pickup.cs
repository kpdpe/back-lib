using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class Pickup
    {
        [JsonProperty("pickup_id")]
        public string PickupID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transportation_service_id")]
        public string TransportationServiceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("transportation_contact_info")]
        public ContactInformation? TransportationContactInfo { get; set; } = null;

        [JsonProperty("active_class_id")]
        public string ActiveClassID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("class_name")]
        public string ClassName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("class_time")]
        public DateTime? ClassTime { get; set; } = null;

        [JsonProperty("contact_information")]
        public ContactInformation? ContactInfo { get; set; } = null;

        [JsonProperty("pickup_information")]
        public PickupInformation? PickupInfo { get; set; } = null;

        [JsonProperty("pickup_quantity")]
        public long PickupQuantity { get; set; } = 1;

        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Unconfirm);
    }
}
