using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public sealed class EmailEngagementConfiguration
    {
        [JsonProperty("engagement_tracking_enabled")]
        public bool EngagementTrackingEnabled { get; set; }
    }

    public class ApplicationSettings
    {
        [JsonProperty("email")]
        public EmailEngagementConfiguration? Email { get; set; }

        [JsonProperty("processor_fees")]
        public Dictionary<string, ProcessorFee>? ProcessorFees { get; set; } = null;

        [JsonProperty("channel_fees")]
        public Dictionary<string, FeeStructure>? ChannelFees { get; set; } = null;

        [JsonProperty("personalization")]
        public OrganizationPersonalization? Personalization { get; set; } = null;

        [JsonProperty("marketing_job_table")]
        public string? MarketingJobTable { get; set; } = null;

        [JsonProperty("incident_table")]
        public string? IncidentTable { get; set; } = null;

        [JsonProperty("email_editor_proposals")]
        public EmailEditorProposalSettings? EmailEditorProposals { get; set; } = null;

        [JsonProperty("referral_settings")]
        public ReferralSettings? ReferralSettings { get; set; } = null;
    }
}
