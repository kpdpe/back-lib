using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System.Collections.Generic;

namespace ScanPay.AI.Model
{
    public class CampaignRecommendationCard
    {
        [JsonProperty("recommendation_id")]
        public string RecommendationID { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string CampaignName { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("tagline")]
        public string Tagline { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("goal_amount")]
        public decimal GoalAmount { get; set; }

        [JsonProperty("end_date")]
        public string EndDate { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("is_open_ended")]
        public bool IsOpenEnded { get; set; }

        [JsonProperty("call_to_action")]
        public string CallToAction { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("image_url")]
        public string ImageUrl { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("image_id")]
        public string ImageID { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("image_uri")]
        public string ImageUri { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("image_prompt")]
        public string ImagePrompt { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("purpose")]
        public string FundraisingPurpose { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("audience")]
        public List<string> Audience { get; set; } =
            new();

        [JsonProperty("giving_model")]
        public string GivingModel { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("supports_recurring")]
        public bool SupportsRecurring { get; set; }

        [JsonProperty("recommendation")]
        public string Recommendation { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("summary")]
        public string Summary { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("status")]
        public string Status { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("actions")]
        public List<JourneyAction> Actions { get; set; } =
            new();
    }
}