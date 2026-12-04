using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Team.Model
{
    public class UpdateTeamMemberRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_account_id")]
        public string OwnerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_id")]
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("team_id")]
        public string TeamID { get; set; } = DefaultValue.EMPTY_STRING;

        // email of the member
        [JsonProperty("member_id")]
        public string MemberID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("team_member")]
        public TeamMember TeamMember { get; set; } = null;
    }
}
