using Newtonsoft.Json;
using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class SpotlightItem
    {
        // Null means that the referenced campaign/general fund could not be found.
        [JsonProperty("received_amount", NullValueHandling = NullValueHandling.Include)]
        public decimal? ReceivedAmount { get; set; }

        [JsonProperty("goal_amount", NullValueHandling = NullValueHandling.Include)]
        public decimal? GoalAmount { get; set; }

        [JsonProperty("has_target_goal")]
        public bool HasTargetGoal { get; set; }

        [JsonProperty("percent_goal", NullValueHandling = NullValueHandling.Include)]
        public decimal? PercentGoal { get; set; }

        // Number of collected donations, not a count of distinct donors.
        [JsonProperty("donation_count", NullValueHandling = NullValueHandling.Include)]
        public long? DonationCount { get; set; }

        [JsonProperty("campaign_type", NullValueHandling = NullValueHandling.Include)]
        public string? CampaignType { get; set; }

        [JsonProperty("spotlight_item_id")]
        public string SpotlightItemID { get; set; } = DefaultValue.EMPTY_STRING;

        // campaign id
        [JsonProperty("campaign_id")]
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        // campaign name
        [JsonProperty("campaign_name")]
        public string CampaignName { get; set; } = DefaultValue.EMPTY_STRING;

        // description of the cause
        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        // cause image
        [JsonProperty("image_url")]
        public string ImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // cause video
        [JsonProperty("video_url")]
        public string VideoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // donate now url
        [JsonProperty("donate_now_url")]
        public string DonateNowUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // learn more url
        [JsonProperty("learn_more_url")]
        public string LearnMoreUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // type of the headline, cause, organization, etc
        [JsonProperty("type")]
        public string Type { get; set; } = SpotlightItemType.TypeToString(SpotlightItemType.Type.Cause);

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Created);

        [JsonProperty("headline_message")]
        public string HeadlineMessage { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("runway")]
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        // organization name 
        [JsonProperty("organization_name")]
        public string OrganizationName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("mission")]
        public string Mission { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("summary")]
        public string Summary { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("category")]
        public string Category { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("stage")]
        public string Stage { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("location")]
        public string Location { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("logo_url")]
        public string LogoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("featured_campaign_id")]
        public string FeaturedCampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("impact_highlights")]
        public List<string> ImpactHighlights { get; set; } = new List<string>();

        [JsonProperty("featured")]
        public bool Featured { get; set; } = false;

        [JsonProperty("sort_order")]
        public int SortOrder { get; set; } = 0;

        // community id - this is id of a community, individual, or organization.
        [JsonProperty("community_id")]
        public string CommunityID { get; set; } = AppConfigSettings.MASTER_ACCOUNT_ID;

        // community, platform, oganization , individual, etc.
        [JsonProperty("community_type")]
        public string CommunityType { get; set; } = DataModel.Model.CommunityType.TypeToString(Model.CommunityType.Type.Platform);

        [JsonProperty("qrcode_url")]
        public string QRCodeUrl { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
