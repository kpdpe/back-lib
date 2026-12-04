using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Spotlight.Model
{
    public class CreateSpotlightItemRequest : LambdaRequest
    {
        [JsonProperty("community_id")]
        public string CommunityID { get; set; } = AppConfigSettings.MASTER_ACCOUNT_ID;

        // type = headline/cause -> campaign id, type = organization -> organization id
        [JsonProperty("campaign_id")]
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        // spotlight item type: headline, cause, or organization 
        [JsonProperty("type")]
        public string Type { get; set; } = SpotlightItemType.TypeToString(SpotlightItemType.Type.Cause);

        // active/inactive 
        [JsonProperty("status_state")]
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Running);

        // a message to display for the headline item.  otherwise, this field is ignored
        [JsonProperty("headline_message")]
        public string HeadlineMessage { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
