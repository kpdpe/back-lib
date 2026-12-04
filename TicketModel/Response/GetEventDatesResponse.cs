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
    public class GetEventDatesResponse : LambdaResponse
    {
        [JsonProperty("event_id")]
        public string EventID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("scheduled_dates")]
        public List<TicketEventDate> ScheduledDates { get; set; } = new List<TicketEventDate>();
    }
}
