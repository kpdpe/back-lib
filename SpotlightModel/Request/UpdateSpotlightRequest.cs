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
    public class UpdateSpotlightItemRequest : LambdaRequest
    {
        [JsonProperty("community_id")]
        public string CommunityID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("spotlight_item_id")]
        public string SpotlightItemID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Running);

        // a message to display for the headline item.  otherwise, this field is ignored
        [JsonProperty("headline_message")]
        public string HeadlineMessage { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
