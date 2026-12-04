using Newtonsoft.Json;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;

namespace ScanPay.DataModel.Model
{
    public class CampaignInfo
    {
        [JsonProperty("create_date")]
        public System.DateTime? CreateDate { get; set; }

        [JsonProperty("owner_id")]
        public string OwnerID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_name")]
        public string OwnerName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_display_name")]
        public string OwnerDisplayName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign")]
        public string Campaign { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("tagline")]
        public string TagLine { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("qrcode_id")]
        public string QRCodeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("qrcode_url")]
        public string QRCodeUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("poster_url")]
        public string PosterUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("image_url")]
        public string ImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("video_url")]
        public string VideoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("received_amount")]
        public decimal ReceivedAmount { get; set; } = 0;

        [JsonProperty("goal_amount")]
        public decimal GoalAmount { get; set; } = 1000000;

        [JsonProperty("percent_goal")]
        public int PercentGoal { get; set; } = 0;

        [JsonProperty("likes")]
        public long Likes { get; set; } = 0;

        [JsonProperty("gifts")]
        public long Gifts { get; set; } = 0;

        [JsonProperty("start_date")]
        public string StartDate { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("end_date")]
        public string EndDate { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("has_target_goal")]
        public bool HasTargetGoal { get; set; } = false;

        [JsonProperty("has_target_timeframe")]
        public bool HasTargetTimeframe { get; set; } = false;

        [JsonProperty("show_details")]
        public bool ShowDetails { get; set; } = false;

        [JsonProperty("social_media_sharing")]
        public bool SocialMediaSharing { get; set; } = true;

        [JsonProperty("show_full_page")]
        public bool ShowFullPage { get; set; } = false;

        [JsonProperty("reference_count")]
        public long ReferenceCount { get; set; } = 0;

        [JsonProperty("show_campaign")]
        public bool ShowCampaign { get; set; } = false;

        [JsonProperty("give_now_url")]
        public string GiveNowUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("give_now_tinyurl_code")]
        public string GiveNowTinyUrlShortCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("tiny_url_code")]
        public string TinyUrlShortCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("runway")]
        public string Runway { get; set; } = RunwayType.TypeToString(RunwayType.Type.Dev);

        [JsonProperty("donor_create_team")]
        public bool AllowDonorCreateTeam { get; set; } = true;

        [JsonProperty("call_to_action_buttons")]
        public CallToActionButtons CallToActionButtons { get; set; } = new CallToActionButtons();

        // url friendly name
        [JsonProperty("slug")]
        public string Slug { get; set; } = DefaultValue.EMPTY_STRING;

        // code for the class... support UI instead of asking for guuid
        [JsonProperty("code")]
        public string Code { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
