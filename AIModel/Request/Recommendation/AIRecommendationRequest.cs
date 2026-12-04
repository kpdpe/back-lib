using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.AI.Model
{
    public class AIRecommendationRequest: LambdaRequest
    {
        [JsonProperty("recommendation_id")]
        public string RecommendationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("channel")]
        public string Channel { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("cause_statement")]
        public string CauseStatement { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("existing_values")]
        public Dictionary<string, object?> ExistingValues { get; set; } = new();

        [JsonProperty("requested_fields")]
        public List<string> RequestedFields { get; set; } = new();

        [JsonProperty("generate_images")]
        public bool GenerateImages { get; set; } = true;

        [JsonProperty("recommendation_ready")]
        public bool RecommendationReady { get; set; } = true;

        [JsonProperty("missing_fields")]
        public List<string> MissingFields { get; set; } = new();

        [JsonProperty("assistant_message")]
        public string AssistantMessage { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ui")]
        public JourneyUIResponse? UI { get; set; }
    }
}
