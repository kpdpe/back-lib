using Amazon.DynamoDBv2.DocumentModel;
using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.DataModel.Model
{
    public sealed class OperationsAccess
    {
        [JsonProperty("allowed")] public bool Allowed { get; set; }
        [JsonProperty("can_delegate")] public bool CanDelegate { get; set; }
        [JsonProperty("is_platform_operator")] public bool IsPlatformOperator { get; set; }
        [JsonProperty("organization_id")] public string OrganizationID { get; set; } = "";
    }

    public static class OperationsAccessPolicy
    {
        public static bool IsPlatformOperator(string groups) => Groups(groups).Contains("platform-operators", StringComparer.Ordinal);
        private static IEnumerable<string> Groups(string groups) => (groups ?? "").Split(',').Select(x => x.Trim(' ', '[', ']', '"'));
        private static bool Available(AccountDb? account, string runway) => account != null && account.Runway == runway &&
            new[] { "created", "confirmed", "activated", "verified", "onboarding", "onboarded" }.Contains(account.AccountStatus);

        // Pure evaluation is shared by runtime authorization and focused regression checks.
        public static OperationsAccess Evaluate(AccountDb? caller, OrganizationStaffDb? staff, AccountDb? organization, string groups, string runway)
        {
            var access = new OperationsAccess();
            if (caller == null || !Available(caller, runway)) return access;
            access.IsPlatformOperator = IsPlatformOperator(groups);
            // Temporary compatibility: existing editors retain access, but cannot designate accounts.
            access.Allowed = access.IsPlatformOperator || Groups(groups).Contains("resource-center-editors", StringComparer.Ordinal);
            if (caller.AccountType == "organization")
            {
                access.OrganizationID = caller.AccountID;
                access.CanDelegate = caller.IsPlatformAccount;
                access.Allowed |= caller.IsPlatformAccount;
            }
            else if (caller.AccountType == "staff" && staff != null && staff.OrganizationStaffID == caller.AccountID &&
                staff.AccountID == caller.AccountID && staff.Runway == runway &&
                new[] { "confirmed", "activated", "verified", "onboarded" }.Contains(staff.StatusState) &&
                organization != null && Available(organization, runway) && organization.AccountID == staff.OrganizationID && organization.AccountType == "organization")
            {
                access.OrganizationID = organization.AccountID;
                access.Allowed |= organization.IsPlatformAccount && staff.Privilege?.AccessOperations == true;
            }
            return access;
        }

        private static async Task<JObject?> ReadAsync(string table, string key, string id, ILambdaContext context)
        {
            if (string.IsNullOrWhiteSpace(id)) return null;
            using var db = DbCRUD<AccountDb>.DBClient(context);
            var response = await db.GetItemAsync(new GetItemRequest { TableName = table,
                Key = new Dictionary<string, AttributeValue> { [key] = new AttributeValue(id) }, ConsistentRead = true });
            return response.Item?.Count > 0 ? JObject.Parse(Document.FromAttributeMap(response.Item).ToJson()) : null;
        }

        public static async Task<AccountDb?> ReadAccountAsync(string id, ILambdaContext context) =>
            (await ReadAsync("Account", "AccountID", id, context))?.ToObject<AccountDb>();

        public static async Task<OrganizationStaffDb?> ReadStaffAsync(string id, ILambdaContext context)
        {
            var json = await ReadAsync("OrganizationStaff", "OrganizationStaffID", id, context);
            var staff = json?.ToObject<OrganizationStaffDb>();
            // PocoDynamo stores CLR names while API JSON uses snake_case.
            if (staff != null && json?["Privilege"] is JObject privilege)
            {
                staff.Privilege ??= new StaffPrivilege();
                foreach (var property in typeof(StaffPrivilege).GetProperties())
                {
                    var attribute = (JsonPropertyAttribute?)Attribute.GetCustomAttribute(property, typeof(JsonPropertyAttribute));
                    property.SetValue(staff.Privilege, (bool?)(privilege[property.Name] ?? privilege[attribute?.PropertyName ?? property.Name]) ?? false);
                }
            }
            return staff;
        }

        public static async Task<OperationsAccess> GetAccessAsync(string accountId, string groups, ILambdaContext context)
        {
            var caller = await ReadAccountAsync(accountId, context);
            var staff = caller?.AccountType == "staff" ? await ReadStaffAsync(accountId, context) : null;
            var organization = staff != null ? await ReadAccountAsync(staff.OrganizationID, context) : null;
            return Evaluate(caller, staff, organization, groups, AWSBaseClass.GetAlias(context));
        }

        public static async Task RequireAsync(string accountId, string groups, ILambdaContext context)
        {
            if (!(await GetAccessAsync(accountId, groups, context)).Allowed)
                throw ResponseStatusFactory.Forbidden("Operations Management access is required.");
        }

        public static async Task RequireStaffWriteAsync(string callerId, string organizationId, string? staffId, bool? accessOperations, ILambdaContext context)
        {
            var caller = await ReadAccountAsync(callerId, context);
            var runway = AWSBaseClass.GetAlias(context);
            var membership = caller?.AccountType == "staff" ? await ReadStaffAsync(callerId, context) : null;
            var target = string.IsNullOrEmpty(staffId) ? null : await ReadStaffAsync(staffId, context);
            ValidateStaffWrite(caller, membership, target, organizationId, staffId, accessOperations, runway);
        }

        public static void ValidateStaffWrite(AccountDb? caller, OrganizationStaffDb? membership, OrganizationStaffDb? target,
            string organizationId, string? staffId, bool? accessOperations, string runway)
        {
            string callerId = caller?.AccountID ?? "";
            bool owner = caller != null && Available(caller, runway) && caller.AccountType == "organization" && caller.AccountID == organizationId;
            bool sameStaff = Available(caller, runway) && membership?.OrganizationID == organizationId && membership.OrganizationStaffID == callerId && membership.AccountID == callerId &&
                membership.Runway == runway && new[] { "confirmed", "activated", "verified", "onboarded" }.Contains(membership.StatusState);
            if (!owner && !sameStaff) throw ResponseStatusFactory.Forbidden("Staff must belong to the current organization.");
            if (!string.IsNullOrEmpty(staffId))
            {
                if (target == null || target.OrganizationStaffID != staffId || target.OrganizationID != organizationId || target.Runway != runway)
                    throw ResponseStatusFactory.Forbidden("Staff must belong to the current organization.");
            }
            bool changesOperations = accessOperations.HasValue && accessOperations.Value != (target?.Privilege?.AccessOperations ?? false);
            if (changesOperations && !(owner && caller?.IsPlatformAccount == true))
                throw ResponseStatusFactory.Forbidden("Only a designated platform organization owner may manage Operations Management access.");
        }

        public static async Task SetDesignationAsync(string callerId, string groups, string organizationId, bool enabled, ILambdaContext context)
        {
            var access = await GetAccessAsync(callerId, groups, context);
            if (!access.IsPlatformOperator) throw ResponseStatusFactory.Forbidden("Platform administrator access is required.");
            var target = await ReadAccountAsync(organizationId, context);
            string runway = AWSBaseClass.GetAlias(context);
            if (target == null || !Available(target, runway) || target.AccountType != "organization")
                throw ResponseStatusFactory.BadRequest("An active organization in the current environment is required.");
            using var db = DbCRUD<AccountDb>.DBClient(context);
            await db.UpdateItemAsync(new UpdateItemRequest { TableName = "Account",
                Key = new Dictionary<string, AttributeValue> { ["AccountID"] = new AttributeValue(organizationId) },
                UpdateExpression = "SET IsPlatformAccount = :enabled, LastUpdate = :now",
                ConditionExpression = "attribute_exists(AccountID) AND Runway = :runway AND AccountType = :type",
                ExpressionAttributeValues = new Dictionary<string, AttributeValue> {
                    [":enabled"] = new AttributeValue { BOOL = enabled }, [":now"] = new AttributeValue(DateTime.UtcNow.ToString("o")),
                    [":runway"] = new AttributeValue(runway), [":type"] = new AttributeValue("organization") } });
        }
    }
}
