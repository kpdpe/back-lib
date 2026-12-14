using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System.Linq;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.CRM.Model;

/// <summary>Template-only delegation. Never substitutes for ordinary CRM membership.</summary>
public static class CrmTemplateOperatorAccess
{
    public static async Task RequireAsync(string actor, string organization, string groups, ILambdaContext context)
    {
        var access = await OperationsAccessPolicy.GetAccessAsync(actor, groups, context);
        var caller = await OperationsAccessPolicy.ReadAccountAsync(actor, context);
        string runway = AWSBaseClass.GetAlias(context);
        if (!access.Allowed || (!access.IsPlatformOperator && !access.CanDelegate) ||
            caller == null || caller.Runway != runway ||
            !new[] { "created", "confirmed", "activated", "verified", "onboarding", "onboarded" }.Contains(caller.AccountStatus))
            throw ResponseStatusFactory.Forbidden("Platform template access is required.");
        if (organization == AppConfigSettings.MASTER_ACCOUNT_ID) return;
        var tenant = await OperationsAccessPolicy.ReadAccountAsync(organization, context);
        if (tenant == null || tenant.AccountID != organization || tenant.AccountType != "organization" || tenant.Runway != runway)
            throw ResponseStatusFactory.Forbidden("The selected nonprofit is unavailable.");
    }
}
