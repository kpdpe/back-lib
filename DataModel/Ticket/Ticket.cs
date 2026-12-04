using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class EventTicket
    {
        [JsonProperty("event_ticket_id")]
        public string EventTicketID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ticket_event")]
        public string TicketEvent { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ticket_type")]
        public string TicketType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("location_name")]
        public string LocationName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("location")]
        public Address? Location { get; set; } = null;

        [JsonProperty("campaign")]
        public string Campaign { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_id")]
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("event_date")]
        public DateTime? EventDate { get; set; } = null;

        [JsonProperty("last_updated")]
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

        [JsonProperty("purchase_date")]
        public DateTime? PurchaseDate { get; set; } = null;

        [JsonProperty("updated_by")]
        public string UpdatedByAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("admissions_per_ticket")]
        public int AdmissionsPerTicket { get; set; } = 1;

        [JsonProperty("price")]
        public decimal Price { get; set; } = 0;

        [JsonProperty("number_of")]
        public long NumberOf { get; set; } = 1;

        [JsonProperty("quantity")]
        public long Quantity { get; set; } = 1;

        [JsonProperty("ticket_status")]
        public string TicketStatus { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Published);

        [JsonProperty("ticket_url")]
        public string TicketUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ticket_number")]
        public string TicketNumber { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
