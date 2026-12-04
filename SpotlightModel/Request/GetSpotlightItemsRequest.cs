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
    public class GetSpotlightItemsRequest : LambdaRequest
    {
        [JsonProperty("community_id")]
        public string CommunityID { get; set; } = AppConfigSettings.MASTER_ACCOUNT_ID;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Running);
    }
}
