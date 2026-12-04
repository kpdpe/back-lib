using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class CampaignPublishFailureCard
    {
        [JsonProperty("name")]
        public string CampaignName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("error_message")]
        public string ErrorMessage { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("retryable")]
        public bool Retryable { get; set; }

        [JsonProperty("recommended_next_steps")]
        public List<string> RecommendedNextSteps { get; set; } = new();

        [JsonProperty("actions")]
        public List<JourneyAction>? Actions { get; set; } = new();
    }
}
