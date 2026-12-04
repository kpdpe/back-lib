using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class Community
    {
        [JsonProperty("community_id")]
        public string CommunityID { get; set; } = DefaultValue.EMPTY_STRING;

        // account that owns the community.  For now, this is the same as communityID -- added in case we want to support multiple communities per account in the future.
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        // default to organization's video url
        [JsonProperty("video_url")]
        public string VideoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("base64_image")]
        public string base64Image { get; set; } = DefaultValue.EMPTY_STRING;

        // default to organization url
        [JsonProperty("image_url")]
        public string ImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("base64_logo")]
        public string base64Logo { get; set; } = DefaultValue.EMPTY_STRING;

        // default to organization url
        [JsonProperty("logo_url")]
        public string LogoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("last_update")]
        public DateTime LastUpdateDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("runway")]
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("tagline")]
        public string Tagline { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ein")]
        public string EIN { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization")]
        public string Organization { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("privacy_state")]
        public string PrivacyState { get; set; } = PrivacyAttribute.AttributeToString(PrivacyAttribute.Attribute.Private);

        // url friendly name
        [JsonProperty("slug")]
        public string Slug { get; set; } = DefaultValue.EMPTY_STRING;

        // code for the class... support UI instead of asking for guuid
        [JsonProperty("code")]
        public string Code { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
