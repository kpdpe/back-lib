using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class CampaignPublishSuccessCard
    {
        [JsonProperty("campaign_id")]
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string CampaignName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("headline")]
        public string Headline { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("goal_amount")]
        public decimal GoalAmount { get; set; }

        [JsonProperty("supports_recurring")]
        public bool SupportsRecurring { get; set; }

        [JsonProperty("campaign_url")]
        public string CampaignUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("qr_code_url")]
        public string QRCodeUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("poster_url")]
        public string PosterUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("recommended_next_steps")]
        public List<string>? RecommendedNextSteps { get; set; } = new();

        [JsonProperty("actions")]
        public List<JourneyAction>? Actions { get; set; } = new();
    }
}
