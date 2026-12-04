using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.CRM.Model
{
    public class ProcessTriggerEventRequest : LambdaRequest
    {
        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("trigger_event_type")]
        public string TriggerEventType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("trigger_event_payload")]
        public string TriggerEventPayload { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
