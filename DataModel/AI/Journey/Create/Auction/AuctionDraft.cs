using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using System.Collections.Generic;

namespace ScanPay.AI.Model
{
    public class AuctionDraft
    {
        [JsonProperty("auction_name")]
        public string AuctionName { get; set; } = "";

        [JsonProperty("headline")]
        public string Headline { get; set; } = "";

        [JsonProperty("story")]
        public string Story { get; set; } = "";

        [JsonProperty("goal_amount")]
        public decimal GoalAmount { get; set; }

        [JsonProperty("auction_type")]
        public string AuctionType { get; set; } = "silent";

        [JsonProperty("start_date")]
        public string StartDate { get; set; } = "";

        [JsonProperty("end_date")]
        public string EndDate { get; set; } = "";

        [JsonProperty("ticket_types")]
        public List<TicketType> TicketTypes { get; set; } =
            new List<TicketType>();

        [JsonProperty("items")]
        public List<AuctionDraftItem> Items { get; set; } =
            new List<AuctionDraftItem>();

        [JsonProperty("outreach_plan")]
        public List<OutreachPlanItem> OutreachPlan { get; set; } =
            new List<OutreachPlanItem>();

        [JsonProperty("suggested_item_categories")]
        public List<string> SuggestedItemCategories { get; set; } = new();

        [JsonProperty("promotion_plan")]
        public List<PromotionPlanItem> PromotionPlan { get; set; } = new();

        [JsonProperty("run_of_show")]
        public List<RunOfShowItem> RunOfShow { get; set; } = new();

        [JsonProperty("compliance_notes")]
        public List<string> ComplianceNotes { get; set; } = new();
    }

    public class AuctionDraftItem
    {
        [JsonProperty("item_name")]
        public string ItemName { get; set; } = "";

        [JsonProperty("description")]
        public string Description { get; set; } = "";

        [JsonProperty("category")]
        public string Category { get; set; } = "";

        [JsonProperty("starting_bid")]
        public decimal StartingBid { get; set; }

        [JsonProperty("reserve_price")]
        public decimal ReservePrice { get; set; }

        [JsonProperty("bid_increment")]
        public decimal BidIncrement { get; set; }

        [JsonProperty("estimated_value")]
        public decimal EstimatedValue { get; set; }

        [JsonProperty("quantity")]
        public int Quantity { get; set; } = 1;

        [JsonProperty("donor_name")]
        public string DonorName { get; set; } = "";
    }

    public class PromotionPlanItem
    {
        [JsonProperty("channel")]
        public string Channel { get; set; } = "";

        [JsonProperty("activity")]
        public string Activity { get; set; } = "";
    }

    public class RunOfShowItem
    {
        [JsonProperty("time")]
        public string Time { get; set; } = "";

        [JsonProperty("activity")]
        public string Activity { get; set; } = "";
    }
}
