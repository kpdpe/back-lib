using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.SocialSharingAPIService
{
    public class SocialPostRequest
    {
        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = "";

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = "";

        [JsonProperty("campaign_id")]
        public string CampaignID { get; set; } = "";

        [JsonProperty("platforms")]
        public List<string> Platforms { get; set; } = new();

        [JsonProperty("message")]
        public string Message { get; set; } = "";

        [JsonProperty("media_urls")]
        public List<string> MediaUrls { get; set; } = new();

        [JsonProperty("campaign_url")]
        public string CampaignUrl { get; set; } = "";

        [JsonProperty("schedule_date")]
        public DateTime? ScheduleDate { get; set; }

        [JsonProperty("publish_now")]
        public bool PublishNow { get; set; } = true;
    }
}
