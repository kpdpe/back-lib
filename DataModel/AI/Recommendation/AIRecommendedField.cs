using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class AIRecommendedField
    {
        [JsonProperty("field_name")]
        public string FieldName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("recommendation_type")]
        public string RecommendationType { get; set; } = AIRecommendationType.Text;

        [JsonProperty("suggested_value")]
        public object? SuggestedValue { get; set; }

        [JsonProperty("confidence")]
        public decimal Confidence { get; set; }

        [JsonProperty("explanation")]
        public string Explanation { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("editable")]
        public bool Editable { get; set; } = true;
    }
}
