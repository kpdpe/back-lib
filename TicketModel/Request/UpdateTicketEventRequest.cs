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
    public class UpdateTicketEventRequest: UpdateEventRequest
    {
        // ticket types 
        [JsonProperty("ticket_types")]
        public List<TicketType> TicketTypes { get; set; } = new List<TicketType>();

        [JsonProperty("event_type")]
        public string Type { get; set; } = EventType.TypeToString(EventType.Type.Ticket);
    }
}
