using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.CRM.Model
{
    public partial class CRMOperation
    {
        private static readonly string[] ImportTextFields = {
            "FirstName", "LastName", "Phone", "AddressLine1", "AddressLine2", "City", "State", "PostalCode",
            "Country", "Gender", "MaritalStatus", "ContactType", "PreferredContactMethod" };

        public static string NormalizeImportKey(string value) => (value ?? "").Trim().ToUpperInvariant();

        // Stable IDs make retry/concurrent creates converge without a new table or index.
        // Existing records always retain their original IDs.
        public static string ContactImportIdentity(string kind, params string[] parts)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(new[] { kind }.Concat(parts))));
            return new Guid(bytes.Take(16).ToArray()).ToString();
        }

        public static void MergeImportValues(DonorContact target, DonorContact incoming)
        {
            foreach (var field in ImportTextFields)
            {
                var property = typeof(DonorContact).GetProperty(field);
                var value = ((string)property.GetValue(incoming))?.Trim();
                if (!string.IsNullOrWhiteSpace(value)) property.SetValue(target, value);
            }
            if (incoming.DOB.HasValue) target.DOB = incoming.DOB;
            if (incoming.EmailOptIn.HasValue) target.EmailOptIn = incoming.EmailOptIn;
            if (incoming.PhoneOptIn.HasValue) target.PhoneOptIn = incoming.PhoneOptIn;
            if (incoming.MailOptIn.HasValue) target.MailOptIn = incoming.MailOptIn;
            if (incoming.ProfessionalProfile != null)
            {
                target.ProfessionalProfile ??= new ProfessionalProfile();
                if (!string.IsNullOrWhiteSpace(incoming.ProfessionalProfile.Company))
                    target.ProfessionalProfile.Company = incoming.ProfessionalProfile.Company.Trim();
                if (!string.IsNullOrWhiteSpace(incoming.ProfessionalProfile.LinkedInUrl))
                    target.ProfessionalProfile.LinkedInUrl = incoming.ProfessionalProfile.LinkedInUrl.Trim();
            }
        }

        public static Dictionary<string, object> BuildImportContactChanges(DonorContactDb existing, DonorContact incoming)
        {
            var changes = new Dictionary<string, object>();
            foreach (var field in ImportTextFields)
            {
                var value = ((string)typeof(DonorContact).GetProperty(field).GetValue(incoming))?.Trim();
                if (!string.IsNullOrWhiteSpace(value)
                    && !string.Equals(value, (string)typeof(DonorContactDb).GetProperty(field).GetValue(existing), StringComparison.Ordinal))
                    changes[field] = value;
            }
            if (incoming.DOB.HasValue && incoming.DOB != existing.DOB) changes["DOB"] = incoming.DOB.Value;
            foreach (var field in new[] { "EmailOptIn", "PhoneOptIn", "MailOptIn" })
            {
                var value = (bool?)typeof(DonorContact).GetProperty(field).GetValue(incoming);
                if (value.HasValue && value.Value != (bool)typeof(DonorContactDb).GetProperty(field).GetValue(existing))
                {
                    changes[field] = value.Value;
                    changes["LastUpdate" + field.Replace("OptIn", "Optin")] = DateTime.UtcNow;
                }
            }
            var profile = existing.ProfessionalProfile ?? new ProfessionalProfile();
            var newProfile = new ProfessionalProfile();
            bool profileChanged = false;
            if (!string.IsNullOrWhiteSpace(incoming.ProfessionalProfile?.Company)
                && incoming.ProfessionalProfile.Company.Trim() != profile.Company)
            {
                newProfile.Company = incoming.ProfessionalProfile.Company.Trim();
                if (existing.ProfessionalProfile != null) changes["ProfessionalProfile.Company"] = newProfile.Company;
                profileChanged = true;
            }
            if (!string.IsNullOrWhiteSpace(incoming.ProfessionalProfile?.LinkedInUrl)
                && incoming.ProfessionalProfile.LinkedInUrl.Trim() != profile.LinkedInUrl)
            {
                newProfile.LinkedInUrl = incoming.ProfessionalProfile.LinkedInUrl.Trim();
                if (existing.ProfessionalProfile != null) changes["ProfessionalProfile.LinkedInUrl"] = newProfile.LinkedInUrl;
                profileChanged = true;
            }
            if (profileChanged && existing.ProfessionalProfile == null) changes["ProfessionalProfile"] = newProfile;
            if (changes.Count > 0) changes["LastUpdate"] = DateTime.UtcNow;
            return changes;
        }

        public static void ApplyImportContactChanges(DonorContactDb contact, IDictionary<string, object> changes)
        {
            foreach (var change in changes)
            {
                if (change.Key.StartsWith("ProfessionalProfile.", StringComparison.Ordinal))
                {
                    contact.ProfessionalProfile ??= new ProfessionalProfile();
                    typeof(ProfessionalProfile).GetProperty(change.Key.Substring("ProfessionalProfile.".Length))
                        .SetValue(contact.ProfessionalProfile, change.Value);
                }
                else typeof(DonorContactDb).GetProperty(change.Key).SetValue(contact, change.Value);
            }
        }

        public static async Task<List<DonorContactDb>> GetImportContactSnapshotAsync(string organizationID, ILambdaContext context)
        {
            var result = new List<DonorContactDb>();
            await foreach (var contact in DbCRUD<DonorContactDb>.QueryAsync(new QueryRequest
            {
                TableName = "DonorContact", IndexName = "OrganizationID-index",
                KeyConditionExpression = "OrganizationID = :org",
                ExpressionAttributeValues = new Dictionary<string, AttributeValue> { [":org"] = new AttributeValue(organizationID) }
            }, context)) result.Add(contact);
            return result;
        }

        public static async Task<(DonorContactDb Contact, string Outcome)> ImportDonorContactAsync(
            string organizationID, DonorContactDb existing, DonorContact incoming, ILambdaContext context)
        {
            if (string.IsNullOrWhiteSpace(organizationID) || !FormatValue.IsEmail(incoming.Email))
                throw new ArgumentException("A valid organization and email are required.");
            if (existing == null)
            {
                var created = new DonorContactDb
                {
                    DonorContactID = ContactImportIdentity("contact", organizationID, NormalizeImportKey(incoming.Email)),
                    OrganizationID = organizationID, Email = incoming.Email.Trim(),
                    EmailOptIn = false, PhoneOptIn = false, MailOptIn = false, SMSOptIn = false,
                    StatusState = StatusStateType.StatusToString(StatusStateType.Type.Imported), Runway = GetAlias(context)
                };
                ApplyImportContactChanges(created, BuildImportContactChanges(created, incoming));
                if (await DbCRUD<DonorContactDb>.TryCreateAsync(created, context))
                    return (created, "created");
                existing = await DbCRUD<DonorContactDb>.ReadConsistentAsync(created.DonorContactID, context);
            }
            for (int attempt = 0; attempt < 5; attempt++)
            {
                if (existing == null || existing.OrganizationID != organizationID
                    || NormalizeImportKey(existing.Email) != NormalizeImportKey(incoming.Email))
                    throw new InvalidOperationException("Contact identity changed during import.");
                var changes = BuildImportContactChanges(existing, incoming);
                if (changes.Count == 0) return (existing, "unchanged");
                if (await DbCRUD<DonorContactDb>.TryPatchAsync(existing.DonorContactID, organizationID, existing, changes, context))
                {
                    ApplyImportContactChanges(existing, changes);
                    return (existing, "updated");
                }
                existing = await DbCRUD<DonorContactDb>.ReadConsistentAsync(existing.DonorContactID, context);
            }
            throw new InvalidOperationException("Contact was modified concurrently; retry the row.");
        }

        // Shared by the existing group creation API and CSV import.
        private static async Task<(DonorContactGroup Group, bool Created)> PersistContactGroupAsync(
            string organizationID, DonorContactGroup group, ILambdaContext context)
        {
            var id = ContactImportIdentity("group", organizationID, NormalizeImportKey(group.Name));
            var dbGroup = new DonorContactGroupDb
            {
                DonorContactGroupID = id, OrganizationID = organizationID, Name = group.Name.Trim(),
                Description = group.Description, PrivacyState = group.PrivacyState, GroupType = group.GroupType,
                SelectionCriteria = group.SelectionCriteria, Runway = GetAlias(context)
            };
            bool created = await DbCRUD<DonorContactGroupDb>.TryCreateAsync(dbGroup, context);
            if (!created) dbGroup = await DbCRUD<DonorContactGroupDb>.ReadConsistentAsync(id, context);
            if (dbGroup == null || dbGroup.OrganizationID != organizationID
                || NormalizeImportKey(dbGroup.Name) != NormalizeImportKey(group.Name))
                throw new InvalidOperationException("Group identity conflict.");
            return (DonorContactGroupFromDb(dbGroup, context), created);
        }

        public static async Task<(DonorContactGroup Group, bool Created)> ResolveImportGroupAsync(
            string organizationID, string name, IList<DonorContactGroup> snapshot, ILambdaContext context)
        {
            var matches = snapshot.Where(g => NormalizeImportKey(g.Name) == NormalizeImportKey(name)).ToList();
            if (matches.Count > 1) throw new InvalidOperationException("Multiple groups match this name.");
            if (matches.Count == 1)
            {
                var group = matches[0];
                if (group.OrganizationID != organizationID || !FormatValue.IsEqual(group.GroupType, "managed"))
                    throw new InvalidOperationException("Import requires an organization-owned managed group.");
                return (group, false);
            }
            var result = await PersistContactGroupAsync(organizationID, new DonorContactGroup { Name = name.Trim() }, context);
            if (!FormatValue.IsEqual(result.Group.GroupType, "managed"))
                throw new InvalidOperationException("Import requires a managed group.");
            snapshot.Add(result.Group);
            return result;
        }

        public static async Task<HashSet<string>> GetGroupMembershipIDsAsync(string groupID, ILambdaContext context,
            Amazon.DynamoDBv2.IAmazonDynamoDB clientOverride = null)
        {
            using var ownedClient = clientOverride == null ? DbCRUD<DonorGroupContactDb>.DBClient(context) : null;
            var client = clientOverride ?? ownedClient;
            var ids = new HashSet<string>(StringComparer.Ordinal);
            var request = new QueryRequest
            {
                TableName = "DonorGroupContact", IndexName = "ContactGroupID-index",
                KeyConditionExpression = "ContactGroupID = :group", ProjectionExpression = "ContactID",
                ExpressionAttributeValues = new Dictionary<string, AttributeValue> { [":group"] = new AttributeValue(groupID) }
            };
            do
            {
                var page = await client.QueryAsync(request);
                foreach (var item in page.Items)
                    if (item.TryGetValue("ContactID", out var id) && !string.IsNullOrWhiteSpace(id.S)) ids.Add(id.S);
                request.ExclusiveStartKey = page.LastEvaluatedKey;
            } while (request.ExclusiveStartKey != null && request.ExclusiveStartKey.Count > 0);
            return ids;
        }

        public static Task<bool> CreateGroupMembershipIfAbsentAsync(string groupID, string contactID, ILambdaContext context)
        {
            return DbCRUD<DonorGroupContactDb>.TryCreateAsync(new DonorGroupContactDb
            {
                DonorGroupContactID = ContactImportIdentity("membership", groupID, contactID),
                ContactGroupID = groupID, ContactID = contactID, Runway = GetAlias(context)
            }, context);
        }
    }
}
