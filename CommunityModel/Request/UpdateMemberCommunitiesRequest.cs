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
    public class UpdateMemberCommunitiesRequest: LambdaRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_account_id")]
        public string OwnerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("member_id")]
        public string MemberID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("community_ids")]
        public List<string> CommunityIDs { get; set; } = null;
    }
}
