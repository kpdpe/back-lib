using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class SponsoredCampaign
    {
        [JsonProperty("sponsored_campaign_id")]
        public string SponsoredCampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        // individual id -> sponsor id
        [JsonProperty("individual_id")]
        public string IndividualID { get; set; } = DefaultValue.EMPTY_STRING;

        // campaign id 
        [JsonProperty("campaign_id")]
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        // campaign name 
        [JsonProperty("campaign_name")]
        public string CampaignName { get; set; } = DefaultValue.EMPTY_STRING;

        // campaign image url 
        [JsonProperty("campaign_image_url")]
        public string CampaignImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // campaign image - base64 string 
        [JsonProperty("campaign_image")]
        public string CampaignImage { get; set; } = DefaultValue.EMPTY_STRING;

        // campaign image - base64 string 
        [JsonProperty("delete_campaign_image")]
        public bool DeleteCampaignImage { get; set; } = false;

        // campaign video url 
        [JsonProperty("campaign_video_url")]
        public string CampaignVideoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // Reason for sponsoring the campaign 
        [JsonProperty("reason")]
        public string Reason { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("tagline")]
        public string Tagline { get; set; } = DefaultValue.EMPTY_STRING;


        [JsonProperty("runway")]
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;


        // date of transaction
        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // last update
        [JsonProperty("last_update")]
        public DateTime LastUpdate { get; set; }
        
        [JsonProperty("qrcode_url")]
        public string QRCodeUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // sponsorship poster
        [JsonProperty("poster_url")]
        public string PosterUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // give now url -- with short code
        [JsonProperty("givenow_url")]
        public string GiveNowUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // learn more url -- with short code
        [JsonProperty("learnmore_url")]
        public string LearnMoreUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization")]
        public string Organization { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("sponsored_amount")]
        public decimal SponsoredAmount { get; set; } = 0;

    }
}
