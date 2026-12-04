using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    [Alias("SponsoredCampaign")]
    public class SponsoredCampaignDb
    {
        [PrimaryKey]
        public string SponsoredCampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        // individual id -> sponsor id
        public string IndividualID { get; set; } = DefaultValue.EMPTY_STRING;

        // campaign id 
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        // campaign name 
        public string CampaignName { get; set; } = DefaultValue.EMPTY_STRING;

        // campaign image url 
        public string CampaignImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // campaign video url 
        public string CampaignVideoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // Reason for sponsoring the campaign 
        public string  Reason{ get; set; } = DefaultValue.EMPTY_STRING;

        // tag line
        public string Tagline { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;


        // date of transaction
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // last update
        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        // sponsorship qrcode
        public string QRCodeUrl { get; set; } = DefaultValue.EMPTY_STRING;
        
        // sponsorship poster
        public string PosterUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // give now url
        public string GiveNowUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // learn more url
        public string LearnMoreUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // name of the organization
        public string Organization { get; set; } = DefaultValue.EMPTY_STRING;

        // sponsored amount
        public decimal SponsoredAmount { get; set; } = 0;
    }
}
