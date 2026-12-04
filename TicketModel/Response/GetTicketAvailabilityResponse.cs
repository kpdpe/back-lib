using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Ticket.Model
{
    public class GetTicketAvailabilityResponse :LambdaResponse
    {
        [JsonProperty("available_tickets")]
        public long AvailableTickets { get; set; } = 0;

        [JsonProperty("event_datetime")]
        public DateTime? EventDateTime { get; set;} = null;

        [JsonProperty("event_name")]
        public string EventName { get; set;} = DefaultValue.EMPTY_STRING;

        [JsonProperty("location_name")]
        public string LocationName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("location_address")]
        public Address LocationAddress { get; set; } = new Address();

        [JsonProperty("ticket_types")]
        public List<TicketType> TicketTypes{ get; set; } = new List<TicketType>();

    }
}
