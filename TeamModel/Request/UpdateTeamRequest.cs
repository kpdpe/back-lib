using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Team.Model
{
    public class UpdateTeamRequest : LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_account_id")]
        public string OwnerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_id")]
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("team_id")]
        public string TeamID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("team")]
        public DataModel.Model.Team Team { get; set; } = null;

        [JsonProperty("sponsor_account_id")]
        public string SponsorAccountID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
