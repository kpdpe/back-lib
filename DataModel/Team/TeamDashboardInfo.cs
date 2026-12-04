using Amazon.DynamoDBv2.Model;
using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class TeamDashboardInfo
    {
        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_display_name")]
        public string OrganizationDisplayName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_logo")]
        public string OrganizationLogoImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_id")]
        public string CampignID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_info")]
        public CampaignInfo? CampaignInfo { get; set; } = null;

        [JsonProperty("member_id")]
        public string MemberID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("team")]
        public DataModel.Model.Team? SelectedTeam { get; set; } = null;

        // code for tiny_url to the team page
        [JsonProperty("short_code")]
        public string ShortCode { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("available_teams")]
        public List<DataModel.Model.Team> AvailableTeams { get; set; } = new List<Team>();

        // team members
        [JsonProperty("team_members")]
        public List<TeamMember> TeamMembers { get; set; } = new List<TeamMember>();

        [JsonProperty("storefronts")]
        public List<StoreFront> StoreFronts { get; set; } = new List<StoreFront>();

        [JsonProperty("classes")]
        public List<Class> Classes { get; set; } = new List<Class>();

        //!TODO other available services -- remove later
        [JsonProperty("available_services")]
        public List<KeyValuePair<string, bool>>? AvailableServices { get; set; } = null;

        [JsonProperty("available_service_info")]
        public List<ServiceInfo>? AvailableServiceInfoList { get; set; } = null;

        [JsonProperty("contact_list_short_code")]
        public string ContactListShortCode { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
