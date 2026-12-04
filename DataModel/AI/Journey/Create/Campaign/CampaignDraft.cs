using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public class CampaignDraft
    {
        [JsonProperty("name")]
        public string CampaignName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_name")]
        private string LegacyCampaignName { set { if (string.IsNullOrWhiteSpace(CampaignName)) CampaignName = value; } }

        [JsonProperty("headline")]
        public string Headline { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("story")]
        public string Story { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_goal")]
        public decimal CampaignGoal { get; set; }

        [JsonProperty("donation_tiers")]
        public List<DonationTier> DonationTiers { get; set; }
            = new();

        [JsonProperty("outreach_plan")]
        public List<OutreachTask> OutreachPlan { get; set; }
            = new();

        [JsonProperty("giving_model")]
        public string GivingModel { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("supports_recurring")]
        public bool SupportsRecurring { get; set; }
    }
}
