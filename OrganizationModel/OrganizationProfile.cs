using System;
using System.Collections.Generic;
using System.Text;

using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;

namespace ScanPay.Organization.Model
{
    public class OrganizationProfile
    {
        // Null means omitted by older clients; empty string explicitly clears the value.
        [JsonProperty("incorporation_date")]
        public string IncorporationDate { get; set; } = null;

        [JsonProperty("registration_type")]
        public string RegistrationType { get; set; } = null;

        [JsonProperty("care_ofs")]
        public List<CareOf> CareOfs { get; set; } = new List<CareOf>();

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("display_name")]
        public string DisplayName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("type")]
        public string Type { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("industry")]
        public string Industry { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("category")]
        public string Category { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("url")]
        public string Url { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ein")]
        public string EIN { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        // default location for the organization... organization can have multiple locations
        [JsonProperty("address")]
        public string Address { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("businesss_address")]
        public Address BusinessAddress { get; set; } = null;

        [JsonProperty("phone")]
        public string Phone { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("created_on")]
        public DateTime? CreatedOn { get; set; } = null;

        [JsonProperty("location_id")]
        public string LocationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("tag_line")]
        public string TagLine { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("subscription")]
        public string Subscription { get; set; } = SubscriptionType.TypeToString(SubscriptionType.Type.Free);

        [JsonProperty("print_logo_only")]
        public bool PrintLogoOnly { get; set; } = false;

        [JsonProperty("generate_print_logo")]
        public bool GeneratePrintLogo { get; set; }

        [JsonProperty("logo_min_width")]
        public int LogoMinWidth { get; set; }

        [JsonProperty("logo_min_height")]
        public int LogoMinHeight { get; set; }

        [JsonProperty("enhanced_logo_url")]
        public string EnhancedLogoUrl { get; set; } = "";

        [JsonProperty("logo_generation_status")]
        public string LogoGenerationStatus { get; set; } = "";

        [JsonProperty("print_logo_image_url")]
        public string PrintLogoImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("print_logo_image")]
        public string PrintLogoImage { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("delete_print_logo_image")]
        public bool DeletePrintLogoImage { get; set; } = false;

        [JsonProperty("logo_image_url")]
        public string LogoImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // base64 string for updating
        [JsonProperty("logo_image")]
        public string LogoImage { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("image_url")]
        public string ImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // base64 string for uploading
        [JsonProperty("video_url")]
        public string VideoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("image")]
        public string Image { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("delete_image")]
        public bool DeleteImage { get; set; } = false;

        [JsonProperty("delete_logo_image")]
        public bool DeleteLogoImage { get; set; } = false;

        [JsonProperty("geo_info")]
        public GeoInfo GeoInfo { get; set; } = null;

        [JsonProperty("referral_code")]
        public string ReferralCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("contact_list_short_code")]
        public string ContactListShortCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("community_id")]
        public string CommunityID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("custom_channel_fees")]
        public Dictionary<string, FeeStructure> CustomChannelFees { get; set; } = null;

        [JsonProperty("custom_subscription")]
        public DataModel.Model.Subscription CustomSubscription { get; set; } = null;

        [JsonProperty("allow_external_sponsorship")]
        public bool AllowExternalSponsorship { get; set; } = true;

        [JsonProperty("call_to_action_buttons")]
        public CallToActionButtons CallToActionButtons { get; set; } = null;

        [JsonProperty("slug")]
        public string Slug { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("code")]
        public string Code { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("types")]
        public List<OrganizationType> Types { get; set; } = new List<OrganizationType>();

        [JsonProperty("ai_recommendation_id")]
        public string AIRecommendationID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}