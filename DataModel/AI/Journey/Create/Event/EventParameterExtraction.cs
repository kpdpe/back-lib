using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class EventParameterExtraction
    {
        [JsonProperty("event_fundraiser_type")]
        public string EventFundraiserType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("event_type")]
        public string EventType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("goal_amount")]
        public decimal? GoalAmount { get; set; }

        [JsonProperty("event_date")]
        public string EventDate { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("event_audience")]
        public List<string> EventAudience { get; set; } = new();

        [JsonProperty("expected_attendance")]
        public int? ExpectedAttendance { get; set; }

        [JsonProperty("event_location")]
        public string EventLocation { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("event_budget")]
        public decimal? EventBudget { get; set; }

        [JsonProperty("ticket_price")]
        public decimal? TicketPrice { get; set; }

        [JsonProperty("ticket_types")]
        public List<TicketType> TicketTypes { get; set; } = new();

        [JsonProperty("sub_journey_parameters")]
        public Dictionary<string, object?> SubJourneyParameters { get; set; } = new();
    }
}
