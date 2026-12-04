using Newtonsoft.Json;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public abstract class EmailTask : TaskBase
    {
        [JsonProperty("channel_id")]
        public string ChannelID { get; set; }

        [JsonProperty("channel_type")]
        public string ChannelType { get; set; }

        [JsonProperty("subject")]
        public string Subject { get; set; }

        [JsonProperty("body")]
        public string Body { get; set; }

        public override string GetTaskType()
        {
            return TaskType.SendCampaignEmail;
        }
    }
}
