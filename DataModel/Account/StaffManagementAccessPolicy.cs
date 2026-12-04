using Amazon.Lambda.Core;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ScanPay.Utility.Model.AWS;
using System;
using System.Linq;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.DataModel.Model
{
    public static class StaffManagementAccessPolicy
    {
        private static bool Available(AccountDb? account, string runway) => account != null && account.Runway == runway &&
            new[] { "created", "confirmed", "activated", "verified", "onboarding", "onboarded" }.Contains(account.AccountStatus);

        public static void Validate(AccountDb? caller, OrganizationStaffDb? membership, AccountDb? organization,
            OrganizationStaffDb? target, string organizationId, string? staffId, StaffPrivilege? requested, string action, string runway, bool platformAdministrator = false)
        {
            platformAdministrator = platformAdministrator && Available(caller, runway);
            bool owner = Available(caller, runway) && caller!.AccountType == "organization" && caller.AccountID == organizationId;
            bool manager = Available(caller, runway) && caller!.AccountType == "staff" &&
                membership?.AccountID == caller.AccountID && membership.OrganizationStaffID == caller.AccountID &&
                membership.OrganizationID == organizationId && membership.Runway == runway &&
                new[] { "confirmed", "activated", "verified", "onboarded" }.Contains(membership.StatusState) &&
                membership.Privilege?.AccessStaffMember == true;
            if (!Available(organization, runway) || organization!.AccountType != "organization" || organization.AccountID != organizationId || (!owner && !manager && !platformAdministrator))
                throw ResponseStatusFactory.Forbidden("Manage Staff Members access is required for this organization.");
            if (!string.IsNullOrEmpty(staffId) && (staffId == organizationId || target == null || target.OrganizationStaffID != staffId ||
                target.AccountID != staffId || target.OrganizationID != organizationId || target.Runway != runway))
                throw ResponseStatusFactory.Forbidden("The target must be a staff member of this organization.");
            if (action == "read") return;
            if (staffId == caller?.AccountID)
                throw ResponseStatusFactory.Forbidden("Staff cannot change or remove their own staff access.");
            if (!owner && !platformAdministrator && target != null && (target.Privilege?.AccessStaffMember == true || target.Privilege?.AccessOperations == true))
                throw ResponseStatusFactory.Forbidden("Only the organization owner may manage staff administrators.");
            if (!owner && staffId == caller!.AccountID)
                throw ResponseStatusFactory.Forbidden("Staff cannot change or remove their own staff access.");
            if (action == "delete" || requested == null) return;
            var previous = target?.Privilege ?? new StaffPrivilege();
            if (requested.AccessOperations != previous.AccessOperations && !((owner || platformAdministrator) && organization.IsPlatformAccount))
                throw ResponseStatusFactory.Forbidden("Only a designated platform organization owner may manage Operations Management access.");
            if (!owner && !platformAdministrator && requested.AccessStaffMember != previous.AccessStaffMember)
                throw ResponseStatusFactory.Forbidden("Only the organization owner may grant Manage Staff Members access.");
            if (!owner && !platformAdministrator)
                foreach (var property in typeof(StaffPrivilege).GetProperties().Where(p => p.PropertyType == typeof(bool)))
                    if ((bool)property.GetValue(requested)! && !(bool)property.GetValue(previous)! && !(bool)property.GetValue(membership!.Privilege)!)
                        throw ResponseStatusFactory.Forbidden("Staff can grant only permissions they hold.");
        }

        public static Task RequireAsync(string callerId, string organizationId, string? staffId, StaffPrivilege? requested, string action, ILambdaContext context) =>
            RequireAsync(callerId, organizationId, staffId, requested, action, context, null);

        public static async Task RequireAsync(string callerId, string organizationId, string? staffId, StaffPrivilege? requested, string action, ILambdaContext context, JObject? request)
        {
            var caller = await OperationsAccessPolicy.ReadAccountAsync(callerId, context);
            var membership = caller?.AccountType == "staff" ? await OperationsAccessPolicy.ReadStaffAsync(callerId, context) : null;
            var organization = caller?.AccountID == organizationId ? caller : await OperationsAccessPolicy.ReadAccountAsync(organizationId, context);
            var target = string.IsNullOrWhiteSpace(staffId) ? null : await OperationsAccessPolicy.ReadStaffAsync(staffId, context);
            // Only API Gateway authorizer claims may supply groups. Never read groups from a body.
            var claims = request?["requestContext"]?["authorizer"]?["claims"];
            string groups = (string?)claims?["sub"] == callerId ? (string?)claims?["cognito:groups"] ?? "" : "";
            var callerOrganization = membership == null ? null : await OperationsAccessPolicy.ReadAccountAsync(membership.OrganizationID, context);
            var access = OperationsAccessPolicy.Evaluate(caller, membership, callerOrganization, groups, AWSBaseClass.GetAlias(context));
            bool platformAdministrator = access.Allowed && (access.IsPlatformOperator || access.CanDelegate);
            Validate(caller, membership, organization, target, organizationId, staffId, requested, action, AWSBaseClass.GetAlias(context), platformAdministrator);
        }

        public static void Audit(string actorId, string organizationId, string staffId, string action, StaffPrivilege? privilege, ILambdaContext context) =>
            context.Logger.LogLine(JsonConvert.SerializeObject(new { event_type = "staff_management", actor_id = actorId,
                organization_id = organizationId, staff_id = staffId, action, privilege, occurred_at = DateTime.UtcNow,
                request_id = context.AwsRequestId }));
    }
}
