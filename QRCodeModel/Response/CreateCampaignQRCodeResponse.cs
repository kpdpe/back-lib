using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.QRCode.Model
{
    public class CreateCampaignQRCodeResponse: CreateQRCodeResponse
    {
        [JsonProperty("campaign_id")]
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_image_url")]
        public string CampaignImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_video_url")]
        public string CampaignVideoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_poster_url")]
        public string CampaignPosterUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_url")]
        public string CampaignUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_qrcode_url")]
        public string CampaignQRCodeUrl { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
