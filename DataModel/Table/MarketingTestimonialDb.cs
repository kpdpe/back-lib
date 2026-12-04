using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    [Alias("MarketingTestimonial")]
    public class MarketingTestimonialDb
    {
        [PrimaryKey]
        public string TestimonialID { get; set; } = DefaultValue.EMPTY_STRING;

        public string Quote { get; set; } = DefaultValue.EMPTY_STRING;

        public string PersonName { get; set; } = DefaultValue.EMPTY_STRING;

        public string PersonTitle { get; set; } = DefaultValue.EMPTY_STRING;

        public string OrganizationName { get; set; } = DefaultValue.EMPTY_STRING;

        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        public string ImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        public string OutcomeMetric { get; set; } = DefaultValue.EMPTY_STRING;

        public List<string> CapabilityTags { get; set; } = new List<string>();

        public string Status { get; set; } = MarketingPublishStatus.Draft;

        public bool Featured { get; set; } = false;

        public int SortOrder { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DefaultValue.UtcNow();

        public DateTime UpdatedAt { get; set; } = DefaultValue.UtcNow();

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
