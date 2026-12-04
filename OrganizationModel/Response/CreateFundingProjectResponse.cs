using Newtonsoft.Json;
using ScanPay.Utility.Model;

namespace ScanPay.Organization.Model
{
    public class CreateFundingProjectResponse
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("project_id")]
        public string ProjectID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
