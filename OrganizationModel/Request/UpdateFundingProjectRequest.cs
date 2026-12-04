using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;

namespace ScanPay.Organization.Model
{
    public class UpdateFundingProjectRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("project_id")]
        public string ProjectID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("request_amount")]
        public decimal RequestAmount { get; set; } = 0;

        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("status")]
        public string Status { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("project_contact")]
        public string Contact { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payout")]
        public PayoutStructure Payout { get; set; } = new PayoutStructure();
    }
}
