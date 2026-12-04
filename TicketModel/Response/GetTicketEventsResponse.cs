using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Event.Model;
using ScanPay.Utility.Model;
using System.Collections.Generic;

namespace ScanPay.Ticket.Model
{
    public class GetTicketEventsResponse: GetEventsResponse
    {

        [JsonProperty("event_type")]
        public string Type { get; set; } = EventType.TypeToString(EventType.Type.Ticket);
    }
}
