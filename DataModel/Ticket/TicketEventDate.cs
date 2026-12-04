using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class TicketEventDate
    {
        [JsonProperty("event_date")]
        public DateTime EventDate { get; set; } = DateTime.MinValue;

        [JsonProperty("ticket_event_times")]
        public List<TicketEventTime> EventTimes { get; set; } = new List<TicketEventTime>();
    }
}
