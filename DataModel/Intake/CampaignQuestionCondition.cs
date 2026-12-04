using Newtonsoft.Json;
namespace ScanPay.DataModel.Model
{
    public class CampaignQuestionCondition
    {
        [JsonProperty("minimum_amount")] public decimal MinimumAmount { get; set; }
        [JsonProperty("exclusive_minimum")] public bool ExclusiveMinimum { get; set; }
        [JsonProperty("frequency")] public string Frequency { get; set; } = "both";
        [JsonProperty("depends_on")] public string DependsOn { get; set; } = "";

        public bool Eligible(decimal amount, string frequency)
        {
            var amountMatches = ExclusiveMinimum ? amount > MinimumAmount : amount >= MinimumAmount;
            return amountMatches && (Frequency == "both" || Frequency == frequency ||
                (Frequency == "recurring" && !string.IsNullOrEmpty(frequency) && frequency != "onetime"));
        }
    }
}
