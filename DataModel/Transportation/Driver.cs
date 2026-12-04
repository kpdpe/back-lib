using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class Driver
    {
        [JsonProperty("transportation_service_id")]
        public string TransportationServiceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("contact_info")]
        public ContactInformation? ContactInfo { get; set; } = null;

        [JsonProperty("vehicle_info")]
        public VehicleInformation? VehicleInfo { get; set; } = null;
    }
}
