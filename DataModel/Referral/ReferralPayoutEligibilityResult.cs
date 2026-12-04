using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ReferralPayoutEligibilityResult
    {
        [JsonProperty("is_eligible")]
        public bool IsEligible { get; set; }
        
        [JsonProperty("recommended_status")]
        public string RecommendedStatus { get; set; } = "";

        [JsonProperty("passed_rules")]
        public List<string> PassedRules { get; set; }
            = new();
        
        [JsonProperty("failed_rules")]
        public List<string> FailedRules { get; set; }
            = new();

        public string Reason =>
            FailedRules.Count > 0
                ? string.Join(" | ", FailedRules)
                : "Eligible";
    }
}
