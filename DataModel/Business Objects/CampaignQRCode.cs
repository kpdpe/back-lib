using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class CampaignQRCode: QRCode
    {
        [JsonProperty("create_date")]
        public DateTime? CreateDate { get; set; }

        [JsonProperty("qrcode_id")]
        public string QRCodeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("location_id")]
        public string LocationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("start_date")]
        public DateTime? StartDate { get; set; } = null;

        [JsonProperty("end_date")]
        public DateTime? EndDate { get; set; } = null;

        [JsonProperty("s3_path")]
        public string S3Path { get; set; } = DefaultValue.EMPTY_STRING;

        // qrcode url
        [JsonProperty("url")]
        public string Url { get; set; } = DefaultValue.EMPTY_STRING;

        // an image associated to the campagn
        [JsonProperty("image_url")]
        public string ImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // video for the campaign
        [JsonProperty("video_url")]
        public string VideoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // poster for the campaign
        [JsonProperty("poster_url")]
        public string PosterUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("goal_amount")]
        public decimal GoalAmount { get; set; } = 0;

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

        [JsonProperty("show_campaign")]
        public bool ShowCampaign { get; set; } = false;

        [JsonProperty("Update")]
        public string Update { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("tagline")]
        public string Tagline { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("donor_create_team")]
        public bool AllowDonorCreateTeam { get; set; } = true;

        [JsonProperty("call_to_action_buttons")]
        public CallToActionButtons CallToActionButtons { get; set; } = new CallToActionButtons();

        [JsonProperty("slug")]
        public string Slug { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("code")]
        public string Code { get; set; } = DefaultValue.EMPTY_STRING;


    }
}
