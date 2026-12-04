using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class WorkshopParameterExtraction
    {
        [JsonProperty("workshop_topic")]
        public string WorkshopTopic { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("workshop_audience")]
        public List<string> WorkshopAudience { get; set; } = new();

        [JsonProperty("workshop_date")]
        public string WorkshopDate { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("workshop_frequency")]
        public string WorkshopFrequency { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ticket_price")]
        public decimal? TicketPrice { get; set; }

        [JsonProperty("ticket_types")]
        public List<TicketType> TicketTypes { get; set; } = new();

        [JsonProperty("capacity")]
        public int? Capacity { get; set; }

        [JsonProperty("instructor_type")]
        public string InstructorType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("venue_type")]
        public string VenueType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("suggested_donation")]
        public decimal? SuggestedDonation { get; set; }

        [JsonProperty("is_recurring")]
        public bool? IsRecurring { get; set; }
    }
}
