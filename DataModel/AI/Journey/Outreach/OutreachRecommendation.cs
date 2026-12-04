using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public class OutreachRecommendation
    {
        [JsonProperty("outreach_types")]
        public List<string> OutreachTypes { get; set; } =
            new List<string>();

        [JsonProperty("donor_groups")]
        public List<string> DonorGroups { get; set; } =
            new List<string>();

        [JsonProperty("donor_group_names")]
        public List<string> DonorGroupNames { get; set; } =
            new List<string>();

        [JsonProperty("social_platforms")]
        public List<string> SocialPlatforms { get; set; } =
            new List<string>();

        [JsonProperty("duration_weeks")]
        public int DurationWeeks { get; set; }

        [JsonProperty("email_count")]
        public int EmailCount { get; set; }

        [JsonProperty("sms_count")]
        public int SmsCount { get; set; }

        [JsonProperty("social_post_count")]
        public int SocialPostCount { get; set; }

        [JsonProperty("recommendation")]
        public string Recommendation { get; set; } = DefaultValue.EMPTY_STRING;

    }
}