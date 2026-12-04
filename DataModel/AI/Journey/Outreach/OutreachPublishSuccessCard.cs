using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public class OutreachPublishSuccessCard
    {
        [JsonProperty("journey_instance_id")]
        public string JourneyInstanceID { get; set; }
            = DefaultValue.EMPTY_STRING;

        [JsonProperty("conversation_id")]
        public string ConversationID { get; set; }
            = DefaultValue.EMPTY_STRING;

        [JsonProperty("journey_type")]
        public string JourneyType { get; set; }
            = DefaultValue.EMPTY_STRING;

        [JsonProperty("stage")]
        public string Stage { get; set; }
            = DefaultValue.EMPTY_STRING;

        [JsonProperty("status_state")]
        public string StatusState { get; set; }
            = DefaultValue.EMPTY_STRING;

        [JsonProperty("parent_journey_instance_id")]
        public string ParentJourneyInstanceID { get; set; }
            = DefaultValue.EMPTY_STRING;

        [JsonProperty("parent_journey_type")]
        public string ParentJourneyType { get; set; }
            = DefaultValue.EMPTY_STRING;

        [JsonProperty("resource_type")]
        public string ResourceType { get; set; }
            = DefaultValue.EMPTY_STRING;

        [JsonProperty("resource_id")]
        public string ResourceID { get; set; }
            = DefaultValue.EMPTY_STRING;

        [JsonProperty("summary")]
        public string Summary { get; set; }
            = DefaultValue.EMPTY_STRING;

        [JsonProperty("status")]
        public string Status { get; set; }
            = DefaultValue.EMPTY_STRING;

        [JsonProperty("publish_date")]
        public DateTime PublishDate { get; set; }

        [JsonProperty("scheduled_task_count")]
        public int ScheduledTaskCount { get; set; }

        [JsonProperty("recommended_next_steps")]
        public List<string> RecommendedNextSteps { get; set; }
            = new();

        [JsonProperty("actions")]
        public List<JourneyAction> Actions { get; set; }
            = new();
    }
}