using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;

namespace ScanPay.Organization.Model
{
    public class FundingProject
    {
        [JsonProperty("project_id")]
        public string ProjectID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = FundingStatus.StatusToString(FundingStatus.Status.Activated);

        [JsonProperty("request_amount")]
        public decimal RequestAmount { get; set; } = 0;

        [JsonProperty("funded_amount")]
        public decimal FundedAmount { get; set; } = 0;

        [JsonProperty("percent_funded")]
        public decimal PercentFunded { get; set; } = 0;

        [JsonProperty("number_funders")]
        public int NumberOfFunders { get; set; } = 0;

        [JsonProperty("country")]
        public string Country { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("country_code")]
        public string CountryCode { get; set; } = DataModel.Model.CountryCode.TypeToCode(DataModel.Model.CountryCode.Type.US);

        [JsonProperty("currency_code")]
        public string CurrencyCode { get; set; } = DataModel.Model.CurrencyType.TypeToString(CurrencyType.Type.USD);

        [JsonProperty("notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("contact")]
        public string Contact { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payout")]
        public PayoutStructure Payout { get; set; } = new PayoutStructure();
    }
}
