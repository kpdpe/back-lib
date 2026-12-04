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
    public class AIRecommendationResponse
    {
        [JsonProperty("recommendation_id")]
        public string RecommendationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("channel")]
        public string Channel { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("recommended_values")]
        public Dictionary<string, object?> RecommendedValues { get; set; } = new();

        [JsonProperty("images")]
        public List<AIRecommendedImage>? Images { get; set; } 

        [JsonProperty("summary")]
        public string Summary { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status")]
        public string Status { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("image_status")]
        public string ImageStatus { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("image_error")]
        public string ImageError { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
