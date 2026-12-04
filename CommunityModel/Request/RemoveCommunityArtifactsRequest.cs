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
    public class RemoveCommunityArtifactsRequest: LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("community_id")]
        public string CommunityID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("artifact_id")]
        public string ArtifactID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("artifact_ids")]
        public List<string> CommunityArtifactIDs { get; set; } = new List<string>();
    }
}
