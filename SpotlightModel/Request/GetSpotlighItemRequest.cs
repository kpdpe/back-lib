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
    public class GetSpotlightItemRequest : LambdaRequest
    {
        [JsonProperty("community_id")]
        public string CommunityID { get; set; } = AppConfigSettings.MASTER_ACCOUNT_ID;

        [JsonProperty("spotlight_item_id")]
        public string SpotlightItemID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
