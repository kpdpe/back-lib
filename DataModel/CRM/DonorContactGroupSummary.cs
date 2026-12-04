using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    /// <summary>Contact counts, not unique destinations or guaranteed deliveries.</summary>
    public class DonorContactGroupSummary
    {
        [JsonProperty("total_count")] public int TotalCount { get; set; }
        [JsonProperty("email_count")] public int EmailCount { get; set; }
        [JsonProperty("phone_count")] public int PhoneCount { get; set; }
        [JsonProperty("email_optin_count")] public int EmailOptInCount { get; set; }
        [JsonProperty("phone_optin_count")] public int PhoneOptInCount { get; set; }
        [JsonProperty("sms_optin_count")] public int SMSOptInCount { get; set; }
        [JsonProperty("mail_optin_count")] public int MailOptInCount { get; set; }
        [JsonProperty("email_potential_count")] public int EmailPotentialCount { get; set; }
        [JsonProperty("phone_potential_count")] public int PhonePotentialCount { get; set; }
        [JsonProperty("sms_potential_count")] public int SMSPotentialCount { get; set; }

        [JsonProperty("email_eligible_count")] public int EmailEligibleCount { get; set; }
        [JsonProperty("sms_eligible_count")] public int SmsEligibleCount { get; set; }

        public static DonorContactGroupSummary FromContacts(IEnumerable<DonorContact> contacts, string organizationID)
        {
            var summary = new DonorContactGroupSummary();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var contact in contacts)
            {
                if (contact == null || contact.OrganizationID != organizationID ||
                    string.IsNullOrWhiteSpace(contact.DonorContactID) || !seen.Add(contact.DonorContactID)) continue;
                summary.TotalCount++;
                // Use the same consent, validity and suppression rules as recipient resolution.
                if (RecipientEligibility.Destination(contact, "email") != null) summary.EmailEligibleCount++;
                if (RecipientEligibility.Destination(contact, "sms") != null) summary.SmsEligibleCount++;
                bool email = !string.IsNullOrWhiteSpace(contact.Email);
                bool phone = !string.IsNullOrWhiteSpace(contact.Phone);
                if (email) summary.EmailCount++;
                if (phone) summary.PhoneCount++;
                if (contact.EmailOptIn == true) summary.EmailOptInCount++;
                if (contact.PhoneOptIn == true) summary.PhoneOptInCount++;
                if (contact.SMSOptIn == true) summary.SMSOptInCount++;
                if (contact.MailOptIn == true) summary.MailOptInCount++;
                if (!contact.IsActive || contact.IsArchived || contact.IsSuppressed) continue;
                if (email && contact.EmailOptIn == true) summary.EmailPotentialCount++;
                if (phone && contact.PhoneOptIn == true) summary.PhonePotentialCount++;
                if (phone && contact.SMSOptIn == true) summary.SMSPotentialCount++;
            }
            return summary;
        }
    }
}
