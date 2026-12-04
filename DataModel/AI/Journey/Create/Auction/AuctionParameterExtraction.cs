using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public class AuctionParameterExtraction
    {
        [JsonProperty("auction_type")]
        public string AuctionType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("goal_amount")]
        public decimal? GoalAmount { get; set; }

        [JsonProperty("auction_date")]
        public string AuctionDate { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("auction_audience")]
        public List<string> AuctionAudience { get; set; } = new();

        [JsonProperty("item_count")]
        public int? ItemCount { get; set; }

        [JsonProperty("auction_items")]
        public List<ScanPay.AI.Model.AuctionDraftItem> AuctionItems { get; set; } = new();

        [JsonProperty("ticket_price")]
        public decimal? TicketPrice { get; set; }

        [JsonProperty("ticket_types")]
        public List<TicketType> TicketTypes { get; set; } = new();

        [JsonProperty("has_dinner")]
        public bool? HasDinner { get; set; }

        [JsonProperty("auction_format")]
        public string AuctionFormat { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("venue_type")]
        public string VenueType { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
