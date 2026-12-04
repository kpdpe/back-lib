using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Community.Model
{
    public class RemoveCommunitySpotlightsRequest: LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("community_id")]
        public string CommunityID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("spotlight_id")]
        public string SpotlightID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("spotlight_ids")]
        public List<string> CommunitySpotlightIDs { get; set; } = new List<string>();
    }
}
