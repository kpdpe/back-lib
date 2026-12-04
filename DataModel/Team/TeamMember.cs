using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class TeamMember
    {
        [JsonProperty("team_member_id")]
        public string TeamMemberID { get; set; } = DefaultValue.EMPTY_STRING;

        // team ID
        [JsonProperty("team_id")]
        public string TeamID { get; set; } = DefaultValue.EMPTY_STRING;

        // team code
        [JsonProperty("team_code")]
        public string TeamCode { get; set; } = DefaultValue.EMPTY_STRING;

        // creation date
        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; } = DateTime.UtcNow;

        // last updated
        [JsonProperty("last_update")]
        public DateTime LastUpdate { get; set; } = DateTime.MinValue;

        // id of the individual account on the platform. otherwise, email of the external donor
        [JsonProperty("member_account_id")]
        public string MemberAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("member_email")]
        public string MemberEmail { get; set; } = DefaultValue.EMPTY_STRING;

        // short code for individual's sponsor url 
        [JsonProperty("short_code")]
        public string ShortCode { get; set; } = DefaultValue.EMPTY_STRING;

        // code for the team member 
        [JsonProperty("code")]
        public string Code { get; set; } = DefaultValue.EMPTY_STRING;

        // personal message
        [JsonProperty("message")]
        public string Message { get; set; } = DefaultValue.EMPTY_STRING;

        // personal message
        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        // environment runway
        [JsonProperty("runway")]
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        // personal message
        [JsonProperty("is_captain")]
        public bool IsCaptain { get; set; } = false;

        // qrcode_url
        [JsonProperty("qrcode_url")]
        public string QRCodeUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // base64 string for profile image
        [JsonProperty("profile_image")]
        public string ProfileImage { get; set; } = DefaultValue.EMPTY_STRING;

        // profile_image_url
        [JsonProperty("profile_image_url")]
        public string ProfileImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // collection result
        [JsonProperty("collection_result")]
        public CollectionResult CollectionResult { get; set; } = new CollectionResult();
    }
}
