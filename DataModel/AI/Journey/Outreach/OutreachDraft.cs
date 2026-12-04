using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class OutreachDraft
    {
        [JsonProperty("outreach_draft_id")]
        public string OutreachDraftID { get; set; } = Guid.NewGuid().ToString();

        [JsonProperty("journey_instance_id")]
        public string JourneyInstanceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("parent_journey_instance_id")]
        public string ParentJourneyInstanceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("resource_type")]
        public string ResourceType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("resource_id")]
        public string ResourceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("recommendation")]
        public OutreachRecommendation? Recommendation { get; set; }

        [JsonProperty("assets")]
        public OutreachAssets? Assets { get; set; }

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = "draft";

        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; } = DateTime.UtcNow;

        [JsonProperty("last_update")]
        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
    }
}
