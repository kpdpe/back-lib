using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class JourneyResponse : LambdaResponse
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

        [JsonProperty("account_id")]
        public string AccountID { get; set; }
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

        // Current collected parameters
        [JsonProperty("parameters")]
        public Dictionary<string, object?> Parameters { get; set; } = new();

        // Remaining required parameters
        [JsonProperty("missing_parameters")]
        public List<string> MissingParameters { get; set; }
            = new List<string>();

        [JsonProperty("journey_completion_percent")]
        public int JourneyCompletionPercent { get; set; } = 0;

        // Optional future UI actions
        [JsonProperty("available_actions")]
        public List<string> AvailableActions { get; set; }
            = new List<string>();

        [JsonProperty("draft")]
        public object? Draft { get; set; }

        [JsonProperty("draft_type")]
        public string? DraftType { get; set; }

        [JsonProperty("result")]
        public object? Result { get; set; }

        [JsonProperty("result_type")]
        public string? ResultType { get; set; }

        [JsonProperty(
            "ui",
            NullValueHandling = NullValueHandling.Ignore)]
        public JourneyUIResponse? UI { get; set; }

        [JsonProperty("stage_sequence")]
        public List<string> StageSequence { get; set; }
            = new List<string>();

        [JsonProperty("completed_stages")]
        public List<string> CompletedStages { get; set; }
            = new List<string>();

    }
}
