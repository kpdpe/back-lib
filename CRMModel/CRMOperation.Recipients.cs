using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.CRM.Model
{
    public class AudienceRecipient
    {
        public DonorContact Contact { get; set; }
        public DonorContactGroup Group { get; set; }
        public string Destination { get; set; }
    }
    public sealed class AudienceExclusion
    {
        public DonorContact Contact { get; set; }
        public string Reason { get; set; }
    }
    public class RecipientAudience
    {
        public List<AudienceExclusion> Exclusions { get; set; } = new List<AudienceExclusion>();
        public RecipientSummary Summary { get; set; } = new RecipientSummary();
        public List<AudienceRecipient> Recipients { get; set; } = new List<AudienceRecipient>();
    }
    public partial class CRMOperation
    {
        public static RecipientAudience BuildRecipientAudience(string organizationID, string channel,
            IEnumerable<AudienceRecipient> selected, string countryCode = "US", string runway = null)
        {
            channel = channel?.Trim().ToLowerInvariant();
            if (channel != "email" && channel != "sms") throw ResponseStatusFactory.BadRequest("channel must be email or sms.");
            var result = new RecipientAudience { Summary = new RecipientSummary { Channel = channel } };
            var seen = new HashSet<string>(StringComparer.Ordinal);
            var destinations = new HashSet<string>(StringComparer.Ordinal);
            foreach (var item in selected)
            {
                var contact = item.Contact;
                if (contact == null || contact.OrganizationID != organizationID || string.IsNullOrWhiteSpace(contact.DonorContactID)) continue;
                result.Summary.SelectedContactCount++;
                if (!seen.Add(contact.DonorContactID)) { result.Summary.DuplicateMembershipCount++; continue; }
                result.Summary.UniqueContactCount++;
                var destination = runway == null || RecipientEligibility.MatchesRunway(contact.Runway, runway)
                    ? RecipientEligibility.Destination(contact, channel, countryCode)
                    : null;
                if (destination == null)
                {
                    result.Summary.ExcludedContactCount++;
                    bool visible = runway == null || RecipientEligibility.MatchesRunway(contact.Runway, runway);
                    result.Exclusions.Add(new AudienceExclusion { Contact = visible ? contact : null,
                        Reason = visible && channel == "email" ? EmailExclusionReason(contact) : "unavailable" });
                    continue;
                }
                if (!destinations.Add(destination))
                {
                    result.Summary.DuplicateDestinationCount++;
                    result.Exclusions.Add(new AudienceExclusion { Contact = contact, Reason = "duplicate_address" });
                    continue;
                }
                result.Recipients.Add(new AudienceRecipient { Contact = contact, Group = item.Group, Destination = destination });
            }
            result.Summary.EligibleRecipientCount = result.Recipients.Count;
            return result;
        }

        // Presentation only: Destination and the suppression service still decide eligibility.
        private static string EmailExclusionReason(DonorContact contact)
        {
            if (!contact.IsActive || contact.IsArchived) return "inactive";
            if (contact.IsSuppressed) return "suppressed";
            if (contact.EmailOptIn != true) return "not_subscribed";
            if (string.IsNullOrWhiteSpace(contact.Email)) return "missing_email";
            if (!FormatValue.IsEmail(contact.Email.Trim())) return "invalid_email";
            return "delivery_restriction";
        }

        public static async Task<RecipientAudience> ResolveRecipientAudienceAsync(string organizationID, string channel,
            string groupType, IEnumerable<string> groupIDs, string contactID, ILambdaContext context, string countryCode = "US",
            Amazon.DynamoDBv2.IAmazonDynamoDB clientOverride = null)
        {
            if (string.IsNullOrWhiteSpace(organizationID)) throw ResponseStatusFactory.BadRequest("Account ID is required.");
            var ids = (groupIDs ?? Enumerable.Empty<string>()).Distinct(StringComparer.Ordinal).ToList();
            var type = groupType?.Trim().ToLowerInvariant();
            if (!string.IsNullOrWhiteSpace(contactID) && (ids.Count > 0 || type == "all"))
                throw ResponseStatusFactory.BadRequest("Select a contact or groups, not both.");
            if (string.IsNullOrWhiteSpace(contactID) && type != "managed" && type != "all")
                throw ResponseStatusFactory.BadRequest("Only managed and all audiences can currently be evaluated.");
            var selected = new List<AudienceRecipient>();
            if (string.IsNullOrWhiteSpace(contactID) && type == "all")
            {
                // Only the explicit All Contacts audience needs an organization-wide query.
                var contacts = await GetDonorContactsAsync(organizationID, context, false) ?? new List<DonorContact>();
                selected.AddRange(contacts.Select(contact => new AudienceRecipient { Contact = contact }));
            }
            else
            {
                using var ownedClient = clientOverride == null ? DbCRUD<DonorContactDb>.DBClient(context) : null;
                var client = clientOverride ?? ownedClient;
                if (!string.IsNullOrWhiteSpace(contactID))
                {
                    var stored = await DbCRUD<DonorContactDb>.ReadConsistentAsync(contactID, context, client);
                    if (stored == null || stored.OrganizationID != organizationID)
                        throw ResponseStatusFactory.BadRequest("Contact does not belong to this organization.");
                    selected.Add(new AudienceRecipient { Contact = DonorContactFromDb(stored, context) });
                }
                else
                {
                    var storedGroups = await DbCRUD<DonorContactGroupDb>.ReadManyConsistentAsync(ids, context, client);
                    var groupsByID = storedGroups.Where(group => group.OrganizationID == organizationID &&
                            string.Equals(group.GroupType, "managed", StringComparison.OrdinalIgnoreCase))
                        .ToDictionary(group => group.DonorContactGroupID, group => DonorContactGroupFromDb(group, context));
                    if (ids.Any(id => !groupsByID.ContainsKey(id)))
                        throw ResponseStatusFactory.BadRequest("Selected group is unavailable or is not managed.");
                    var memberships = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
                    foreach (var batch in ids.Chunk(4))
                    {
                        var memberSets = await Task.WhenAll(batch.Select(id => GetGroupMembershipIDsAsync(id, context, client)));
                        for (int index = 0; index < batch.Length; index++) memberships.Add(batch[index], memberSets[index]);
                    }
                    var memberIDs = memberships.Values.SelectMany(members => members).Distinct(StringComparer.Ordinal);
                    var storedContacts = await DbCRUD<DonorContactDb>.ReadManyConsistentAsync(memberIDs, context, client);
                    var contactsByID = storedContacts.Where(contact => contact.OrganizationID == organizationID)
                        .ToDictionary(contact => contact.DonorContactID, contact => DonorContactFromDb(contact, context));
                    // Preserve overlap accounting and first-selected-group attribution, even when batch results are unordered.
                    foreach (var id in ids)
                        foreach (var memberID in memberships[id])
                            if (contactsByID.TryGetValue(memberID, out var contact))
                                selected.Add(new AudienceRecipient { Contact = contact, Group = groupsByID[id] });
                }
            }
            var audience = BuildRecipientAudience(organizationID, channel, selected, countryCode, GetAlias(context));
            if (channel == "email")
            {
                using var suppressionClient = clientOverride == null ? DbCRUD<EmailSuppressionListDb>.DBClient(context) : null;
                var eligibility = new EmailSendEligibilityService(clientOverride ?? suppressionClient, GetAlias(context));
                foreach (var recipient in audience.Recipients.ToList())
                {
                    var decision = await eligibility.CanSendAsync(organizationID, recipient.Destination, EmailMessageCategory.Marketing);
                    if (!decision.IsAllowed)
                    {
                        audience.Exclusions.Add(new AudienceExclusion { Contact = recipient.Contact, Reason = decision.SuppressionReason });
                        audience.Recipients.Remove(recipient);
                        audience.Summary.ExcludedContactCount++;
                    }
                }
                audience.Summary.EligibleRecipientCount = audience.Recipients.Count;
            }
            return audience;
        }
    }
}
