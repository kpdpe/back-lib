using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public class MarketingTestimonial
    {
        [JsonProperty("testimonial_id")]
        public string TestimonialID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("quote")]
        public string Quote { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("person_name")]
        public string PersonName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("person_title")]
        public string PersonTitle { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_name")]
        public string OrganizationName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("image_url")]
        public string ImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("outcome_metric")]
        public string OutcomeMetric { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("capability_tags")]
        public List<string> CapabilityTags { get; set; } = new List<string>();

        [JsonProperty("status")]
        public string Status { get; set; } = MarketingPublishStatus.Draft;

        [JsonProperty("featured")]
        public bool Featured { get; set; } = false;

        [JsonProperty("sort_order")]
        public int SortOrder { get; set; } = 0;

        [JsonProperty("created_at")]
        public DateTime CreatedAt { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("updated_at")]
        public DateTime UpdatedAt { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("runway")]
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
