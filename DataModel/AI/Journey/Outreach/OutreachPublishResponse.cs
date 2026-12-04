using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class OutreachPublishResponse
    {
        [JsonProperty("status")]
        public string Status { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("summary")]
        public string Summary { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("publish_date")]
        public DateTime PublishDate { get; set; }

        [JsonProperty("scheduled_task_count")]
        public int ScheduledTaskCount { get; set; }

        [JsonProperty("email_count")]
        public int EmailCount { get; set; }

        [JsonProperty("social_post_count")]
        public int SocialPostCount { get; set; }
    }
}
