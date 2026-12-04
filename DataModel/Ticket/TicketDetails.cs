using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class Ticket
    {
        [JsonProperty("ticket_id")]
        public string TicketID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ticket_event")]
        public string TicketEvent { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ticket_type")]
        public string TicketType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("event_location")]
        public Address? EventLocation { get; set; } = null;

        [JsonProperty("event_date")]
        public DateTime EventDate { get; set; } = DateTime.MinValue;

        [JsonProperty("event_time")]
        public DateTime EventTime { get; set; } = DateTime.MinValue;

        [JsonProperty("price")]
        public decimal Price { get; set; } = 0;
    }
}
