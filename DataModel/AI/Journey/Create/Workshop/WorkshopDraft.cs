using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class WorkshopDraft
    {
        [JsonProperty("workshop_name")]
        public string WorkshopName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("headline")]
        public string Headline { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("workshop_topic")]
        public string WorkshopTopic { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("workshop_audience")]
        public List<string> WorkshopAudience { get; set; }
            = new();

        [JsonProperty("workshop_date")]
        public string WorkshopDate { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("workshop_frequency")]
        public string WorkshopFrequency { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("is_recurring")]
        public bool? IsRecurring { get; set; }

        [JsonProperty("ticket_price")]
        public decimal? TicketPrice { get; set; }

        [JsonProperty("ticket_types")]
        public List<TicketType> TicketTypes { get; set; } = new();

        [JsonProperty("suggested_donation")]
        public decimal? SuggestedDonation { get; set; }

        [JsonProperty("capacity")]
        public int? Capacity { get; set; }

        [JsonProperty("session_outline")]
        public List<WorkshopSessionItem> SessionOutline { get; set; }
            = new();

        [JsonProperty("promotion_plan")]
        public List<WorkshopPromotionItem> PromotionPlan { get; set; }
            = new();

        [JsonProperty("setup_notes")]
        public List<string> SetupNotes { get; set; }
            = new();
    }
}
