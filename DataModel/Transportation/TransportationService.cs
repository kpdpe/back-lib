using Newtonsoft.Json;
using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class TransportationService
    {
        [JsonProperty("transportation_service_id")]
        public string TransportationServiceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("company")]
        public string Company { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("contact_info")]
        public ContactInformation? ContactInfo { get; set; } = null;

        [JsonProperty("drivers")]
        public List<Driver>? Drivers{ get; set; } = null;

        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = string.Empty;
    }
}
