using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;

namespace ScanPay.AI.Model
{
    public class AIRecommendationResult
    {
        [JsonProperty("recommendation_id")]
        public string RecommendationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("channel")]
        public string Channel
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status")]
        public string Status
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        [JsonProperty("recommended_values")]
        public Dictionary<string, object?> RecommendedValues
        {
            get;
            set;
        } =
            new Dictionary<string, object?>(
                StringComparer.OrdinalIgnoreCase);

        [JsonProperty("images")]
        public List<AIRecommendedImage> Images
        {
            get;
            set;
        } =
            new List<AIRecommendedImage>();

        [JsonProperty("summary")]
        public string Summary
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        [JsonProperty("recommendation_ready")]
        public bool RecommendationReady { get; set; } = true;

        [JsonProperty("missing_fields")]
        public List<string> MissingFields { get; set; } = new();

        [JsonProperty("assistant_message")]
        public string AssistantMessage { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("ui")]
        public JourneyUIResponse? UI { get; set; }

        [JsonProperty("image_status")]
        public string ImageStatus { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("image_error")]
        public string ImageError { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
