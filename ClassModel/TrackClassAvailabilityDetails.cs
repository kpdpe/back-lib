using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;


namespace ScanPay.Class.Model
{
    public class TrackClassAvailabilityDetails
    {
        [JsonProperty("oragnization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("oragnization_name")]
        public string OrganizationName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("total_amount")]
        public decimal TotalAmount { get; set; } = 0;

        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_classorder_infos")]
        public Dictionary<string, CampaignClassSignupOrderInfo> CampaignOrderInfos { get; set; } = new Dictionary<string, CampaignClassSignupOrderInfo>();
    }
}
