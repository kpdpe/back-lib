using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class CommunityMember
    {
        [JsonProperty("community_member_id")]
        public string CommunityMemberID { get; set; } = DefaultValue.EMPTY_STRING;

        // community identifier 
        [JsonProperty("community_owner_id")]
        public string CommunityOwnerID { get; set; } = DefaultValue.EMPTY_STRING;

        // community identifier 
        [JsonProperty("community_id")]
        public string CommunityID { get; set; } = DefaultValue.EMPTY_STRING;

        // organization belonging to the community
        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_name")]
        public string OrganizationName { get; set; } = DefaultValue.EMPTY_STRING;

        // tag line for the organization
        [JsonProperty("tagline")]
        public string Tagline { get; set; } = DefaultValue.EMPTY_STRING;

        // location for the organization
        [JsonProperty("location")]
        public Address Location { get; set; } = new Address();

        // last update date for the community member
        [JsonProperty("last_update")]
        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        // create date for the community member = join date
        [JsonProperty("create_update")]
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // organization white label tiny url
        [JsonProperty("tiny_url")]
        public string TinyUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("runway")]
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("geo_info")]
        public GeoInfo? GeoInfo { get; set; } = null;

        [JsonProperty("ein")]
        public string EIN { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("privacy_state")]
        public string PrivacyState { get; set; } = PrivacyAttribute.AttributeToString(PrivacyAttribute.Attribute.Private);

    }
}
