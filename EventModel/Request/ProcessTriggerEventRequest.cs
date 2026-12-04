using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Queue.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Event.Model
{
    public class ProcessTriggerEventRequest : LambdaRequest
    {
        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("trigger_event_type")]
        public string TriggerEventType { get; set; } = CRMTriggerType.TypeToString(CRMTriggerType.Type.NA);

        // json for the payload - deserialize base on type
        [JsonProperty("trigger_event_payload")]
        public string TriggerEventPayload { get; set; } = null;
    }
}
