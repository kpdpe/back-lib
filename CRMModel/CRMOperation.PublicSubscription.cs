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
    // The public path deliberately does not call the general CRM profile replacement API.
    public interface IPublicSubscriptionStore
    {
        Task<DonorContactDb> Find(string organization, string email);
        Task<DonorContactDb> Read(string id);
        Task<bool> Create(DonorContactDb contact);
        Task<bool> Patch(DonorContactDb snapshot, IDictionary<string, object> changes);
    }
    public partial class CRMOperation
    {
        public static void ValidatePublicSubscription(string organization, DonorContact incoming)
        {
            if (string.IsNullOrWhiteSpace(organization) || incoming == null || incoming.EmailOptIn != true
                || !FormatValue.IsEmail(incoming.Email?.Trim()))
                throw ResponseStatusFactory.BadRequest("A valid email and affirmative email consent are required.");
            if (!string.IsNullOrWhiteSpace(incoming.OrganizationID) && incoming.OrganizationID != organization)
                throw ResponseStatusFactory.BadRequest("Organization context does not match.");
            if (!string.IsNullOrWhiteSpace(incoming.DonorContactID) || !string.IsNullOrWhiteSpace(incoming.UserID) || incoming.GroupIDs?.Count > 0)
                throw ResponseStatusFactory.BadRequest("Public subscriptions cannot select CRM records.");
            var phone = incoming.Phone?.Trim() ?? "";
            if (phone.Length > 0 && (phone.Any(c => !char.IsDigit(c)) || phone.Length != 10))
                throw ResponseStatusFactory.BadRequest("Enter a ten-digit phone number.");
        }
        public static Dictionary<string, object> PublicSubscriptionChanges(DonorContactDb existing, DonorContact incoming)
        {
            var changes = new Dictionary<string, object>();
            // An unauthenticated request may fill missing contact details, never overwrite known details.
            foreach (var field in new[] { "FirstName", "LastName", "Phone", "PostalCode" })
            {
                var value = ((string)typeof(DonorContact).GetProperty(field).GetValue(incoming))?.Trim();
                var old = (string)typeof(DonorContactDb).GetProperty(field).GetValue(existing);
                if (string.IsNullOrWhiteSpace(old) && !string.IsNullOrWhiteSpace(value)) changes[field] = value;
            }
            // No consent, suppression, group, identity, activity or history fields are ever patched.
            return changes;
        }
        public static async Task AcceptPublicSubscriptionAsync(string organization, DonorContact incoming, IPublicSubscriptionStore store, string runway)
        {
            ValidatePublicSubscription(organization, incoming);
            var existing = await store.Find(organization, incoming.Email.Trim());
            if (existing == null)
            {
                var created = new DonorContactDb {
                    DonorContactID = ContactImportIdentity("contact", organization, NormalizeImportKey(incoming.Email)),
                    OrganizationID = organization, Email = incoming.Email.Trim(),
                    FirstName = incoming.FirstName?.Trim() ?? "", LastName = incoming.LastName?.Trim() ?? "",
                    Phone = incoming.Phone?.Trim() ?? "", PostalCode = incoming.PostalCode?.Trim() ?? "",
                    EmailOptIn = true, IsSubscribed = true, PhoneOptIn = false, SMSOptIn = false, MailOptIn = false,
                    IsActive = true, IsArchived = false, IsSuppressed = false,
                    StatusState = StatusStateType.StatusToString(StatusStateType.Type.Created), Runway = runway,
                    LastUpdateEmailOptin = DefaultValue.UtcNow()
                };
                if (await store.Create(created)) return;
                // A concurrent or retried create converges on the existing deterministic organization/email ID.
                existing = await store.Read(created.DonorContactID);
            }
            for (int attempt = 0; attempt < 5; attempt++)
            {
                if (existing == null || existing.OrganizationID != organization || NormalizeImportKey(existing.Email) != NormalizeImportKey(incoming.Email))
                    throw ResponseStatusFactory.BadRequest("Contact identity could not be verified.");
                var changes = PublicSubscriptionChanges(existing, incoming);
                if (changes.Count == 0 || await store.Patch(existing, changes)) return;
                existing = await store.Read(existing.DonorContactID);
            }
            throw ResponseStatusFactory.BadRequest("Please retry your subscription request.");
        }
        private sealed class PublicSubscriptionStore : IPublicSubscriptionStore
        {
            private readonly ILambdaContext context;
            public PublicSubscriptionStore(ILambdaContext context) { this.context = context; }
            public async Task<DonorContactDb> Find(string organization, string email)
            {
                // Reuse existing matching; the fallback reconciles historical email casing within this organization only.
                string id = await ContactExistsAsync(organization, email, context);
                if (!string.IsNullOrWhiteSpace(id)) return await Read(id);
                return (await GetImportContactSnapshotAsync(organization, context))
                    .Where(c => NormalizeImportKey(c.Email) == NormalizeImportKey(email))
                    .OrderBy(c => c.DonorContactID, StringComparer.Ordinal).FirstOrDefault();
            }
            public Task<DonorContactDb> Read(string id) => DbCRUD<DonorContactDb>.ReadConsistentAsync(id, context);
            public Task<bool> Create(DonorContactDb contact) => DbCRUD<DonorContactDb>.TryCreateAsync(contact, context);
            public Task<bool> Patch(DonorContactDb snapshot, IDictionary<string, object> changes) =>
                DbCRUD<DonorContactDb>.TryPatchAsync(snapshot.DonorContactID, snapshot.OrganizationID, snapshot, changes, context);
        }
        public static async Task AcceptPublicSubscriptionAsync(string organization, DonorContact incoming, ILambdaContext context)
        {
            await AcceptPublicSubscriptionAsync(organization, incoming, new PublicSubscriptionStore(context), GetAlias(context));
            await RefreshDonorContactCacheAsync(organization, context, false);
        }
    }
}
