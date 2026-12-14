using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class CRMDonorGroup
    {
        [JsonProperty("group_name")]
        public string GroupName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("group_id")]
        public string GroupID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("selected")]
        public bool Selected { get; set; } = true;

        // Unique contacts within this group; sums across groups can include overlapping members.
        [JsonProperty("contact_count", NullValueHandling = NullValueHandling.Include)] public int? ContactCount { get; set; }
        [JsonProperty("email_eligible_count", NullValueHandling = NullValueHandling.Include)] public int? EmailEligibleCount { get; set; }
        [JsonProperty("sms_eligible_count", NullValueHandling = NullValueHandling.Include)] public int? SmsEligibleCount { get; set; }

        [JsonProperty("estimated_recipient_count")]
        public int? EstimatedRecipientCount { get; set; }
    }

    public class SocialPlatform
    {
        [JsonProperty("platform")]
        public string Platform { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("selected")]
        public bool Selected { get; set; } = true;
    }

    public class OutreachRecommendationCard
    {
        [JsonProperty("outreach_types")]
        public List<string> OutreachTypes { get; set; } =
            new List<string>();

        [JsonProperty("donor_groups")]
        public List<CRMDonorGroup> DonorGroups { get; set; } =
            new List<CRMDonorGroup>();

        [JsonProperty("social_platforms")]
        public List<SocialPlatform> SocialPlatforms { get; set; } =
            new List<SocialPlatform>();

        [JsonProperty("duration_weeks")]
        public int DurationWeeks { get; set; }

        [JsonProperty("email_count")]
        public int EmailCount { get; set; }

        [JsonProperty("can_use_sms")]
        public bool CanUseSms { get; set; }

        [JsonProperty("sms_credits_remaining")]
        public long SmsCreditsRemaining { get; set; }

        [JsonProperty("can_use_social_post")]
        public bool CanUseSocialPost { get; set; }

        [JsonProperty("sms_count")]
        public int SmsCount { get; set; }

        [JsonProperty("social_post_count")]
        public int SocialPostCount { get; set; }

        [JsonProperty("recommendation")]
        public string Recommendation { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("actions")]
        public List<JourneyAction> Actions { get; set; } =
            new List<JourneyAction>();
    }
}
