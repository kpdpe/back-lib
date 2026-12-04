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
    public class JourneyState
    {
        [JsonProperty("journey_instance_id")]
        public string JourneyInstanceID { get; set; }
            = DefaultValue.EMPTY_STRING;

        [JsonProperty("conversation_id")]
        public string ConversationID { get; set; }
            = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; }
            = DefaultValue.EMPTY_STRING;

        [JsonProperty("user_id")]
        public string UserID { get; set; }
            = DefaultValue.EMPTY_STRING;

        // HELP_ME_RAISE_MONEY
        // CREATE_EVENT
        // THANK_DONORS
        // REPORTING
        [JsonProperty("journey_type")]
        public string JourneyType { get; set; }
            = DefaultValue.EMPTY_STRING;

        // DISCOVERY
        // RECOMMEND_STRATEGY
        // CREATE_DRAFT
        // REVIEW_APPROVAL
        // COMPLETED
        [JsonProperty("stage")]
        public string Stage { get; set; }
            = DefaultValue.EMPTY_STRING;

        // active
        // waiting_for_user
        // waiting_for_approval
        // executing
        // completed
        // failed
        [JsonProperty("status_state")]
        public string StatusState { get; set; }
            = DefaultValue.EMPTY_STRING;

        // Generic journey parameters
        [JsonProperty("parameters")]
        public Dictionary<string, object> Parameters { get; set; }
            = new Dictionary<string, object>();

        [JsonProperty("missing_parameters")]
        public List<string> MissingParameters { get; set; }
            = new List<string>();

        [JsonProperty("pending_approval")]
        public Approval? PendingApproval { get; set; }

        [JsonProperty("created_resource")]
        public AICreatedResource? CreatedResource { get; set; }

        [JsonProperty("last_user_message")]
        public string LastUserMessage { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("last_assistant_message")]
        public string LastAssistantMessage { get; set; }
            = DefaultValue.EMPTY_STRING;

        [JsonProperty("version")]
        public int Version { get; set; } = 1;

        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; }
            = DefaultValue.UtcNow();

        [JsonProperty("last_update")]
        public DateTime LastUpdate { get; set; }
            = DefaultValue.UtcNow();

        // Optional TTL/archive
        [JsonProperty("expiration_date")]
        public DateTime? ExpirationDate { get; set; }

        // Helpful for frontend progress bars
        [JsonProperty("journey_completion_percent")]
        public int JourneyCompletionPercent { get; set; } = 0;
    }
}
