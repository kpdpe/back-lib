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
    public class CampaignClassSignupOrderInfo
    {
        [JsonProperty("campaign_id")]
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_name")]
        public string CampaignName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_type")]
        public string CampaignType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("total_amount")]
        public decimal TotalAmount { get; set; } = 0;

        [JsonProperty("class_signup_items")]
        public List<SignupOrderItem> Items { get; set; } = new List<SignupOrderItem>();
    }
}
