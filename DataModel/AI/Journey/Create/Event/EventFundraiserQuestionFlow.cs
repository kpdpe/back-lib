using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class EventFundraiserQuestionFlow
    {
        [JsonProperty("event_fundraiser_type")]
        public string EventFundraiserType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("questions")]
        public List<Question> Questions { get; set; } = new();

        [JsonProperty("recommended_revenue_streams")]
        public List<string> RecommendedRevenueStreams { get; set; } = new();

        [JsonProperty("recommended_sponsors")]
        public List<string> SuggestedSponsors { get; set; } = new();
    }
}
