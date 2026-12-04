using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Store.Model
{
    public class CampaignOrderInfo
    {
        [JsonProperty("campaign_id")]
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_name")]
        public string CampaignName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_type")]
        public string CampaignType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("store_name")]
        public string StoreName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("total_amount")]
        public decimal TotalAmount { get; set; } = 0;

        [JsonProperty("storefront_order_items")]
        public List<StoreFrontOrderItem> Items { get; set; } = new List<StoreFrontOrderItem>();
    }
}
