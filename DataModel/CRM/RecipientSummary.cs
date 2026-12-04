using Newtonsoft.Json;
using System;

namespace ScanPay.DataModel.Model
{
    public class RecipientSummary
    {
        [JsonProperty("channel")] public string Channel { get; set; } = "email";
        [JsonProperty("selected_contact_count")] public long SelectedContactCount { get; set; }
        [JsonProperty("unique_contact_count")] public long UniqueContactCount { get; set; }
        [JsonProperty("eligible_recipient_count")] public long EligibleRecipientCount { get; set; }
        [JsonProperty("excluded_contact_count")] public long ExcludedContactCount { get; set; }
        [JsonProperty("duplicate_membership_count")] public long DuplicateMembershipCount { get; set; }
        [JsonProperty("duplicate_destination_count")] public long DuplicateDestinationCount { get; set; }
        [JsonProperty("calculated_at")] public DateTime CalculatedAt { get; set; } = DateTime.UtcNow;
    }
}
