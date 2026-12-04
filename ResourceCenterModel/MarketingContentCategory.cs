using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ScanPay.ResourceCenter.Model
{
    public sealed class MarketingContentCategory
    {
        [JsonProperty("category")]
        public string Category { get; }

        [JsonProperty("name")]
        public string Name { get; }

        [JsonProperty("description")]
        public string Description { get; }

        public MarketingContentCategory(string category, string name, string description)
        {
            Category = category;
            Name = name;
            Description = description;
        }
    }

    public static class MarketingContentCategories
    {
        public const string General = "general";

        private static readonly IReadOnlyList<MarketingContentCategory> Definitions = Array.AsReadOnly(new[]
        {
            new MarketingContentCategory("getting-started", "Getting Started", "Setup and guidance for using GiveAnywhere."),
            new MarketingContentCategory("fundraising", "Fundraising", "Fundraising strategies, campaigns, and tips."),
            new MarketingContentCategory("donor-engagement", "Donor Engagement", "Donor relationships, communication, and retention."),
            new MarketingContentCategory("events", "Events", "Planning and running fundraising events."),
            new MarketingContentCategory("ai-fundraising", "AI and Fundraising", "Using AI to support nonprofit fundraising."),
            new MarketingContentCategory("product-updates", "Product Updates", "GiveAnywhere features and product news."),
            new MarketingContentCategory("success-stories", "Success Stories", "Nonprofit outcomes and case studies."),
            new MarketingContentCategory("partner-resources", "Partner Resources", "Resources from partners and the nonprofit community."),
            new MarketingContentCategory(General, "General", "Resources without a more specific category.")
        });

        public static List<MarketingContentCategory> GetAll() => Definitions.ToList();

        // Preserve existing custom categories; normalize only recognized IDs/names.
        public static string Normalize(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return General;
            string trimmed = value.Trim();
            string candidate = trimmed.Replace('_', '-').Replace(' ', '-');
            var match = Definitions.FirstOrDefault(item =>
                string.Equals(item.Category, candidate, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(item.Name, trimmed, StringComparison.OrdinalIgnoreCase));
            return match?.Category ?? trimmed;
        }

        public static bool Matches(string storedCategory, string requestedCategory) =>
            string.IsNullOrWhiteSpace(requestedCategory) ||
            string.Equals(Normalize(storedCategory), Normalize(requestedCategory), StringComparison.OrdinalIgnoreCase);
    }
}
