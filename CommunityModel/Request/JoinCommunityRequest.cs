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
    public class JoinCommunityRequest: LambdaRequest
    {
        [JsonProperty("community_owner_id")]
        public string CommunityOwnerID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("community_id")]
        public string CommunityID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("requestor_account_id")]
        public string RequestorAccountID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
