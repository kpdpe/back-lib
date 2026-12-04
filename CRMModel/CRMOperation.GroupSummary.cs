using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ScanPay.CRM.Model
{
    public partial class CRMOperation
    {
        // Enrich response copies only; cached definitions must not contain summary snapshots.
        public static async Task<List<DonorContactGroup>> WithOutreachSummariesAsync(
            string organizationID, IEnumerable<DonorContactGroup> groups, ILambdaContext context)
        {
            var result = (groups ?? Enumerable.Empty<DonorContactGroup>())
                .Where(group => group != null && group.OrganizationID == organizationID)
                .Select(group => new DonorContactGroup
                {
                    DonorContactGroupID = group.DonorContactGroupID, OrganizationID = group.OrganizationID,
                    Name = group.Name, Description = group.Description, CreateDate = group.CreateDate,
                    LastUpdateDate = group.LastUpdateDate, GroupType = group.GroupType,
                    SelectionCriteria = group.SelectionCriteria, PrivacyState = group.PrivacyState
                }).ToList();

            bool HasType(DonorContactGroup group, string type) =>
                string.Equals(group.GroupType?.Trim(), type, StringComparison.OrdinalIgnoreCase);
            if (!result.Any(group => HasType(group, "managed") || HasType(group, "all"))) return result;

            // Read just the summary fields once, without per-contact cache lookups or writes.
            var contacts = await GetGroupSummaryContactsAsync(organizationID, context);
            var contactsByID = contacts.Where(contact => contact.OrganizationID == organizationID)
                .GroupBy(contact => contact.DonorContactID, StringComparer.Ordinal)
                .ToDictionary(group => group.Key, group => group.First(), StringComparer.Ordinal);
            var memberships = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
            var managedIDs = result.Where(group => HasType(group, "managed"))
                .Select(group => group.DonorContactGroupID).Distinct(StringComparer.Ordinal);

            // Bound concurrent reads, including pagination, rather than serializing every group.
            foreach (var batch in managedIDs.Chunk(8))
            {
                var memberSets = await Task.WhenAll(batch.Select(id => GetGroupMembershipIDsAsync(id, context)));
                for (int index = 0; index < batch.Length; index++) memberships.Add(batch[index], memberSets[index]);
            }

            DonorContactGroupSummary allSummary = null;
            foreach (var group in result)
            {
                if (HasType(group, "all"))
                    group.OutreachSummary = allSummary ??= DonorContactGroupSummary.FromContacts(contacts, organizationID);
                else if (HasType(group, "managed"))
                {
                    // Resolve only members of this group, not the whole organization again.
                    var members = memberships[group.DonorContactGroupID]
                        .Where(contactsByID.ContainsKey).Select(id => contactsByID[id]);
                    group.OutreachSummary = DonorContactGroupSummary.FromContacts(members, organizationID);
                }
            }
            return result;
        }

        private static async Task<List<DonorContact>> GetGroupSummaryContactsAsync(string organizationID, ILambdaContext context)
        {
            var fields = new[] { "DonorContactID", "OrganizationID", "Email", "Phone", "EmailOptIn",
                "PhoneOptIn", "SMSOptIn", "MailOptIn", "IsActive", "IsArchived", "IsSuppressed", "EmailDeliveryStatus" };
            var names = fields.Select((field, index) => new { Key = "#field" + index, Value = field })
                .ToDictionary(field => field.Key, field => field.Value);
            var request = new QueryRequest
            {
                TableName = "DonorContact", IndexName = "OrganizationID-index",
                KeyConditionExpression = "#field1 = :organization",
                ExpressionAttributeValues = new Dictionary<string, AttributeValue> { [":organization"] = new AttributeValue(organizationID) },
                ExpressionAttributeNames = names, ProjectionExpression = string.Join(", ", names.Keys)
            };
            var contacts = new List<DonorContact>();
            await foreach (var stored in DbCRUD<DonorContactDb>.QueryAsync(request, context))
                contacts.Add(DonorContactFromDb(stored, context));
            return contacts;
        }
    }
}
