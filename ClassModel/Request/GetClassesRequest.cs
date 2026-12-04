using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Class.Model
{
    public class GetClassesRequest : LambdaRequest
    {
        [OrganizationIdentity]
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_id")]
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("display_only")]
        public bool DisplayOnly { get; set; } = false;

        [JsonProperty("query")]
        public string Query { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("limit")]
        public int Limit { get; set; } = 50;
    }
}
