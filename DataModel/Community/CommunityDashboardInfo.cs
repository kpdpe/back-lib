using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class CommunityDashboardInfo
    {
        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("communities")]
        public List<Community> Communities { get; set; } = new List<Community>();

        [JsonProperty("community_members")]
        public Dictionary<string, List<CommunityMember>> CommunityMembers { get; set; } = new Dictionary<string, List<CommunityMember>>();
    }
}
