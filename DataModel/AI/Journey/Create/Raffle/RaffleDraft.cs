using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public class RaffleDraft
    {
        [JsonProperty("raffle_name")]
        public string RaffleName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("headline")]
        public string Headline { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("prize")]
        public string Prize { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("prize_value")]
        public decimal? PrizeValue { get; set; }

        [JsonProperty("raffle_prizes")]
        public List<RafflePrizeDraft> RafflePrizes { get; set; } = new();

        [JsonProperty("goal_amount")]
        public decimal GoalAmount { get; set; }

        [JsonProperty("ticket_price")]
        public decimal TicketPrice { get; set; }

        [JsonProperty("ticket_package")]
        public string TicketPackage { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ticket_types")]
        public List<TicketType> TicketTypes { get; set; } = new();

        [JsonProperty("drawing_date")]
        public string DrawingDate { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("promotion_plan")]
        public List<RafflePromotionItem> PromotionPlan { get; set; }
            = new();

        [JsonProperty("compliance_notes")]
        public List<string> ComplianceNotes { get; set; }
            = new();
    }

    public class RafflePrizeDraft
    {
        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("prize_value")]
        public decimal PrizeValue { get; set; }

        [JsonProperty("quantity")]
        public long Quantity { get; set; } = 1;

        [JsonProperty("sponsored_by")]
        public string SponsoredBy { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("disclaimer")]
        public string Disclaimer { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
