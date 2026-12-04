using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class CampaignDetail
    {
        [JsonProperty("creation_source")]
        public string? CreationSource { get; set; }

        [JsonProperty("source_recommendation_id")]
        public string? SourceRecommendationID { get; set; }

        [JsonProperty("source_journey_id")]
        public string? SourceJourneyID { get; set; }

        [JsonProperty("recommendation_id")]
        public string RecommendationID { get; set; } = string.Empty;

        [JsonProperty("owner_account_id")]
        public string OwnerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("start_date")]
        public DateTime? StartDate { get; set; } = null;

        [JsonProperty("end_date")]
        public DateTime? EndDate { get; set; } = null;

        [JsonProperty("goal_amount")]
        public decimal GoalAmount { get; set; } = 0;

        [JsonProperty("image")]
        public string Image { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("image_stream")]
        public Stream? ImageStream { get; set; } = null;

        // ai generated image uri
        [JsonProperty("image_uri")]
        public string ImageUri { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("delete_image")]
        public bool DeleteImage { get; set; } = false;

        [JsonProperty("has_target_goal")]
        public bool? HasTargetGoal { get; set; } = null;

        [JsonProperty("has_target_timeframe")]
        public bool? HasTargetTimeframe { get; set; } = null;

        [JsonProperty("show_details")]
        public bool? ShowDetails { get; set; } = null;

        [JsonProperty("social_media_sharing")]
        public bool? SocialMediaSharing { get; set; } = null;

        [JsonProperty("show_full_page")]
        public bool? ShowFullPage { get; set; } = null;

        [JsonProperty("show_campaign")]
        public bool? ShowCampaign { get; set; } = null;

        [JsonProperty("video_url")]
        public string VideoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("qrcode_url")]
        public string QRCodeUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("poster_url")]
        public string PosterUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("image_url")]
        public string ImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("tagline")]
        public string Tagline { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Running);

        [JsonProperty("donor_create_team")]
        public bool AllowDonorCreateTeam { get; set; } = true;

        [JsonProperty("call_to_action_buttons")]
        public CallToActionButtons CallToActionButtons { get; set; } = new ();

        [JsonProperty("donation_tiers")]
        public List<DonationTier> DonationTiers { get; set; } = new ();

        [JsonProperty("giving_model")]
        public string GivingModel { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
