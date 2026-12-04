using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Queue.Model
{
    public sealed class AIRecommendationPayloadData
    {
        [JsonProperty("recommendation_id")]
        public string RecommendationID { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("journey_instance_id")]
        public string JourneyInstanceID { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("conversation_id")]
        public string ConversationID { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("account_id")]
        public string AccountID { get; set; } =
            DefaultValue.EMPTY_STRING;

        [JsonProperty("session_id")]
        public string SessionID { get; set; } =
            DefaultValue.EMPTY_STRING;
    }
}
