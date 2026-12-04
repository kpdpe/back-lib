using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Event.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Ticket.Model
{
    public class RemoveTicketEventRequest: RemoveEventRequest
    {
        [JsonProperty("event_type")]
        public string Type { get; set; } = EventType.TypeToString(EventType.Type.Ticket);
    }
}
