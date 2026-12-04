using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Queue.Model
{
    public class CRMTriggerEventPayload
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("trigger_type")]
        public string TriggerType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("event_type")]
        public string EventType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("event_type_id")]
        public string EventTypeID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
