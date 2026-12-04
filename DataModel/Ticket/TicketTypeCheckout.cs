using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class TicketTypeCheckout
    {
        [JsonProperty("ticket_type")]
        public TicketType? TicketType { get; set; } = null;

        [JsonProperty("ticket_event")]
        public Event? TicketEvent { get; set; } = null;
    }
}
