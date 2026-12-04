using Newtonsoft.Json;
using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class Conversation
    {
        [JsonProperty("conversation_id")]
        public string ConversationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("recent_messages")]
        public List<ChatMessage> RecentMessages { get; set; } = new List<ChatMessage>();

        [JsonProperty("title")]
        public string Title { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("summary")]
        public string Summary { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ttl_epoch_seconds")]
        public long TtlEpochSeconds { get; set; } = 0;

        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; } = DateTime.UtcNow;

        [JsonProperty("last_update")]
        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        [JsonProperty("last_update_epochms")]
        public long LastUpdateEpochMs { get; set; } = 0;

        [JsonProperty("chat_type")]
        public string Type { get; set; } = ChatType.TypeToString(ChatType.Type.Web);

        //[JsonProperty("events")]
        //public List<ConversationEvent> Events { get; set; } = new();

        [JsonProperty("deleted")]
        public bool IsDeleted { get; set; } = false;

        [JsonProperty("last_respond_id")]
        public string LastResponseID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("last_collection_tool")]
        public string LastCollectionTool { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("runway")]
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("delete_at")]
        public DateTime? DeletedAtUtc { get; set; }

        [JsonProperty("active_journey_instance_id")]
        public string ActiveJourneyInstanceID { get; set; } = "";

        [JsonProperty("active_journey_type")]
        public string ActiveJourneyType { get; set; } = "";

        [JsonProperty("channel")]
        public string Channel { get; set; } = DefaultValue.EMPTY_STRING;

        // Current workflow location: discovery, recommend_strategy,
        // create_draft, review_approval, completed
        [JsonProperty("journey_stage")]
        public string JourneyStage { get; set; } = DefaultValue.EMPTY_STRING;

        // Current workflow status: active, waiting_for_user,
        // waiting_for_approval, processing, completed, failed
        [JsonProperty("journey_status")]
        public string JourneyStatus { get; set; } = DefaultValue.EMPTY_STRING;

        // incomplete or completed
        [JsonProperty("journey_completion_state")]
        public string JourneyCompletionState { get; set; } = "incomplete";

        // Last journey action successfully completed
        [JsonProperty("last_completed_journey_action")]
        public string LastCompletedJourneyAction { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("journey_completed_at")]
        public DateTime? JourneyCompletedAtUtc { get; set; }

        [JsonProperty("last_journey_instance_id")]
        public string LastJourneyInstanceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("last_journey_type")]
        public string LastJourneyType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("last_journey_stage")]
        public string LastJourneyStage { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("last_journey_status")]
        public string LastJourneyStatus { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
