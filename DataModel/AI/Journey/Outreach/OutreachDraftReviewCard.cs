using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class OutreachDraftReviewCard
    {
        [JsonProperty("journey_instance_id")]
        public string JourneyInstanceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("conversation_id")]
        public string ConversationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("journey_type")]
        public string JourneyType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("stage")]
        public string Stage { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("resource_type")]
        public string ResourceType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("resource_id")]
        public string ResourceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("draft")]
        public OutreachDraft? Draft { get; set; }

        [JsonProperty("recommended_next_steps")]
        public List<string> RecommendedNextSteps { get; set; }
            = new();

        [JsonProperty("actions")]
        public List<JourneyAction> Actions { get; set; }
            = new();
    }
}
