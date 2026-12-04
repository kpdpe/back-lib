using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class CampaignParameterExtraction
    {
        [JsonProperty("purpose")]
        public string FundraisingPurpose { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("goal_amount")]
        public decimal? GoalAmount { get; set; }

        [JsonProperty("deadline")]
        public string Deadline { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("audience")]
        public List<string> Audience { get; set; } = new();

        [JsonProperty("giving_model")]
        public string GivingModel { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
