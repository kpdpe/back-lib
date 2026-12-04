using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Organization.Model
{
    public static class OrganizationTimeZone
    {
        public static string Valid(string zone)
        {
            zone = zone?.Trim();
            if (string.IsNullOrEmpty(zone) || !TimeZoneInfo.TryConvertIanaIdToWindowsId(zone, out _)) return null;
            try { TimeZoneInfo.FindSystemTimeZoneById(zone); return zone; }
            catch (TimeZoneNotFoundException) { return null; }
            catch (InvalidTimeZoneException) { return null; }
        }

        public static string Resolve(string organizationZone, string accountZone) => Valid(organizationZone) ?? Valid(accountZone);

        // Re-read both records and condition the write on the exact source timezone.
        // Only the account timezone changes; coordinates, privileges and timestamps are preserved.
        public static async Task SynchronizeAsync(string id, ILambdaContext context, bool required = false)
        {
            using var db = DbCRUD<AccountDb>.DBClient(context);
            var key = new Dictionary<string, AttributeValue> { ["AccountID"] = new AttributeValue(id) };
            var organization = (await db.GetItemAsync(new GetItemRequest { TableName = "Organization", Key = key, ConsistentRead = true })).Item;
            var account = (await db.GetItemAsync(new GetItemRequest { TableName = "Account", Key = key, ConsistentRead = true })).Item;
            var request = BuildSyncRequest(id, AWSBaseClass.GetAlias(context), organization, account, required);
            if (request == null) return;
            try { await db.TransactWriteItemsAsync(request); }
            catch (TransactionCanceledException) { throw ResponseStatusFactory.BadRequest("Organization settings changed. Reload and save the time zone again."); }
        }

        public static TransactWriteItemsRequest BuildSyncRequest(string id, string runway,
            Dictionary<string, AttributeValue> organization, Dictionary<string, AttributeValue> account, bool required)
        {
            string Read(Dictionary<string, AttributeValue> item, string name) => item != null && item.TryGetValue(name, out var value) ? value.S : null;
            if (Read(account, "AccountID") != id || Read(account, "AccountType") != "organization" || Read(account, "Runway") != runway ||
                Read(organization, "AccountID") != id || (!string.IsNullOrWhiteSpace(Read(organization, "Runway")) && Read(organization, "Runway") != runway))
                throw ResponseStatusFactory.BadRequest("Organization time zone context is unavailable.");
            var geo = organization.TryGetValue("GeoInfo", out var savedGeo) ? savedGeo.M : null;
            var zone = Valid(Read(geo, "TimeZoneName"));
            if (zone == null)
            {
                if (required) throw ResponseStatusFactory.BadRequest("Select an organization time zone in your organization profile before completing onboarding.");
                return null;
            }
            if (Read(account, "IANATimeZone") == zone) return null;
            var key = new Dictionary<string, AttributeValue> { ["AccountID"] = new AttributeValue(id) };
            var values = new Dictionary<string, AttributeValue> { [":zone"] = new AttributeValue(zone), [":runway"] = new AttributeValue(runway), [":type"] = new AttributeValue("organization") };
            var condition = "attribute_exists(AccountID) AND Runway = :runway AND AccountType = :type AND ";
            if (account.TryGetValue("IANATimeZone", out var previous)) { values[":previous"] = previous; condition += "IANATimeZone = :previous"; }
            else condition += "attribute_not_exists(IANATimeZone)";
            var sourceValues = new Dictionary<string, AttributeValue> { [":geo"] = savedGeo };
            var sourceCondition = "GeoInfo = :geo AND ";
            if (organization.TryGetValue("Runway", out var orgRunway)) { sourceValues[":runway"] = orgRunway; sourceCondition += "Runway = :runway"; }
            else sourceCondition += "attribute_not_exists(Runway)";
            return new TransactWriteItemsRequest { TransactItems = new List<TransactWriteItem> {
                new TransactWriteItem { ConditionCheck = new ConditionCheck { TableName = "Organization", Key = key, ConditionExpression = sourceCondition, ExpressionAttributeValues = sourceValues } },
                new TransactWriteItem { Update = new Amazon.DynamoDBv2.Model.Update { TableName = "Account", Key = key, UpdateExpression = "SET IANATimeZone = :zone", ConditionExpression = condition, ExpressionAttributeValues = values } }
            }};
        }
    }
}
