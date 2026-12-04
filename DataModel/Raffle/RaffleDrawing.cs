using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class RaffleDrawing
    {
        [JsonProperty("raffle_drawing_id")]
        public string RaffleDrawingID { get; set; } = DefaultValue.EMPTY_STRING;

        // creation date
        [JsonProperty("drawing_datetime")]
        public DateTime DrawingDateTime { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("event_id")]
        public string EventID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("event_name")]
        public string EventName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("raffle_ticket_id")]
        public string RaffleTicketID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ticket_number")]
        public string TicketNumber { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("raffle_prize_id")]
        public string RafflePrizeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("prize_name")]
        public string PrizeName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("winner_contact_info")]
        public ContactInfo? WinnerContactInfo { get; set; } = null;
    }
}
