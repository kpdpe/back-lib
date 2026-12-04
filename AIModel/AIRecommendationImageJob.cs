using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using System.Collections.Generic;

namespace ScanPay.AI.Model
{
    public sealed class AIRecommendationImageJob
    {
        [JsonProperty("recommendation_id")]
        public string RecommendationID { get; set; }

        [JsonProperty("account_id")]
        public string AccountID { get; set; }

        [JsonProperty("channel")]
        public string Channel { get; set; }

        [JsonProperty("images")]
        public List<AIRecommendedImage> Images { get; set; } = new List<AIRecommendedImage>();
    }
}