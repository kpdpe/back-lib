using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public sealed class ConversationView
    {
        [JsonProperty("conversation_id")]
        public string ConversationID { get; set; } = "";

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = "";

        [JsonProperty("title")]
        public string Title { get; set; } = "";

        [JsonProperty("summary")]
        public string Summary { get; set; } = "";

        [JsonProperty("type")]
        public string Type { get; set; } = "";

        [JsonProperty("is_deleted")]
        public bool IsDeleted { get; set; }

        [JsonProperty("ttl_epoch_seconds")]
        public long TtlEpochSeconds { get; set; }

        [JsonProperty("last_update_epoch_ms")]
        public long LastUpdateEpochMs { get; set; }

        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; }

        [JsonProperty("last_update")]
        public DateTime LastUpdate { get; set; }

        [JsonProperty("recent_messages")]
        public List<ConversationMessageView> RecentMessages { get; set; } = new();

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
