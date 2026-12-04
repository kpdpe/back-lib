using ScanPay.Utility.Model;
using System;

namespace ScanPay.DataModel.Model
{
    public static class RecipientEligibility
    {
        // Legacy contacts predate Runway. They retain their organization ownership;
        // an explicit environment must still match the current request.
        public static bool MatchesRunway(string storedRunway, string currentRunway)
        {
            return string.IsNullOrWhiteSpace(storedRunway) ||
                string.Equals(storedRunway, currentRunway, StringComparison.Ordinal);
        }

        // Return the canonical sending destination, or null if this contact is ineligible.
        public static string? Destination(DonorContact contact, string channel, string countryCode = "US")
        {
            if (contact == null || !contact.IsActive || contact.IsArchived || contact.IsSuppressed) return null;
            if (channel == "email")
            {
                var email = contact.Email?.Trim();
                if (contact.EmailOptIn != true || string.IsNullOrWhiteSpace(email) || !FormatValue.IsEmail(email)) return null;
                if (!string.IsNullOrWhiteSpace(contact.EmailDeliveryStatus))
                {
                    var status = EmailDeliveryStatus.StringToStatus(contact.EmailDeliveryStatus);
                    if (status != EmailDeliveryStatus.Status.Delivery && status != EmailDeliveryStatus.Status.Send && status != EmailDeliveryStatus.Status.Open) return null;
                }
                return email.ToLowerInvariant();
            }
            if (channel != "sms") throw new ArgumentException("channel must be email or sms.");
            if (contact.SMSOptIn != true || string.IsNullOrWhiteSpace(contact.Phone)) return null;
            try { return PhoneNumberNormalizer.ToE164(contact.Phone, countryCode); }
            catch (ArgumentException) { return null; }
        }
    }
}
