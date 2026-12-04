using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class CampaignDraftReviewCard
    {
        [JsonProperty("name")]
        public string CampaignName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("headline")]
        public string Headline { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("story")]
        public string Story { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("goal_amount")]
        public decimal GoalAmount { get; set; }

        [JsonProperty("giving_model")]
        public string GivingModel { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("supports_recurring")]
        public bool SupportsRecurring { get; set; }

        [JsonProperty("donation_tiers")]
        public List<DonationTier> DonationTiers { get; set; } = new();

        [JsonProperty("outreach_plan")]
        public List<OutreachTask> OutreachPlan { get; set; } = new();

        [JsonProperty("extracted_parameters")]
        public Dictionary<string, object?> ExtractedParameters { get; set; } = new();

        [JsonProperty("review_prompt")]
        public string ReviewPrompt { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("actions")]
        public List<JourneyAction> Actions { get; set; } = new();
    }
}
