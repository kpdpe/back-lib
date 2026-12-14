using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System.Linq;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.CRM.Model;

/// <summary>The existing CRM membership/AccessCRM policy, shared by CRM and journey email editing.</summary>
public static class CrmOrganizationAccess
{
    private static bool Active(AccountDb account, string runway) => account != null && account.Runway == runway &&
        new[] { "created", "confirmed", "activated", "verified", "onboarding", "onboarded" }.Contains(account.AccountStatus);

    public static void Validate(AccountDb caller, OrganizationStaffDb staff, AccountDb tenant, string tenantID, string runway, bool organizationOnly = false)
    {
        if (!Active(caller, runway) || !Active(tenant, runway) || tenant.AccountID != tenantID ||
            (organizationOnly && tenant.AccountType != "organization"))
            throw ResponseStatusFactory.Forbidden("CRM access is not available.");
        bool owner = caller.AccountID == tenantID && new[] { "organization", "individual" }.Contains(caller.AccountType);
        bool member = caller.AccountType == "staff" && tenant.AccountType == "organization" &&
            staff?.AccountID == caller.AccountID && staff.OrganizationStaffID == caller.AccountID &&
            staff.OrganizationID == tenantID && staff.Runway == runway && staff.Privilege?.AccessCRM == true &&
            new[] { "confirmed", "activated", "verified", "onboarded" }.Contains(staff.StatusState);
        if (!owner && !member) throw ResponseStatusFactory.Forbidden("CRM access to this organization is required.");
    }

    public static async Task RequireAsync(string verifiedActor, string organizationId, ILambdaContext context, bool organizationOnly = false)
    {
        if (string.IsNullOrWhiteSpace(verifiedActor) || string.IsNullOrWhiteSpace(organizationId))
            throw ResponseStatusFactory.Forbidden("Verified caller and organization context are required.");
        var caller = await OperationsAccessPolicy.ReadAccountAsync(verifiedActor, context);
        var staff = caller?.AccountType == "staff" ? await OperationsAccessPolicy.ReadStaffAsync(verifiedActor, context) : null;
        var tenant = verifiedActor == organizationId ? caller : await OperationsAccessPolicy.ReadAccountAsync(organizationId, context);
        Validate(caller, staff, tenant, organizationId, AWSBaseClass.GetAlias(context), organizationOnly);
    }
}
