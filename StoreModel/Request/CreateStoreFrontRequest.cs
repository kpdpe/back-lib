using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Store.Model
{
    public class CreateStoreFrontRequest : LambdaRequest
    {
        [JsonProperty("creation_source")]
        public string? CreationSource { get; set; }
        [JsonProperty("source_recommendation_id")]
        public string? SourceRecommendationID { get; set; }
        [JsonProperty("source_journey_id")]
        public string? SourceJourneyID { get; set; }

        [JsonProperty("require_additional_info")]
        public bool RequireAdditionalInfo { get; set; } = false;

        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("owner_account_id")]
        public string OwnerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("image")]
        public string Image { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("image_uri")]
        public string ImageUri { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("campaign_id")]
        public string CampaignID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("description")]
        public string Description { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
