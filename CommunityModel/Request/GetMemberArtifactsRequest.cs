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
    public class GetMemberArtifactsRequest: LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("community_id")]
        public string CommunityID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("member_ids")]
        public List<string> CommunityMemberIDs { get; set; } = new List<string>();

        [JsonProperty("artifact_type")]
        public string Type { get; set; } = ArtifactType.TypeToString(ArtifactType.Type.BulletinImage);
    }
}
