using Amazon.Lambda.Core;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Linq;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.DataModel.Model
{
    public static class CampaignIntakeAccess
    {
        public static async Task<DonationIntakeOwner> RequireAsync(string operatorID, string campaignID, ILambdaContext context, bool reporting = false)
        {
            var campaign = await DonationIntakeOwner.ReadAsync(campaignID, context);
            var caller = await OperationsAccessPolicy.ReadAccountAsync(operatorID, context);
            var runway = AWSBaseClass.GetAlias(context);
            var active = new[] { "created", "confirmed", "activated", "verified", "onboarding", "onboarded" };
            if (campaign == null || campaign.Runway != runway || caller == null || caller.Runway != runway || !active.Contains(caller.AccountStatus))
                throw ResponseStatusFactory.Forbidden("Campaign access is required.");
            if (caller.AccountType == "organization" && caller.AccountID == campaign.AccountID) return campaign;
            var membership = caller.AccountType == "staff" ? await OperationsAccessPolicy.ReadStaffAsync(operatorID, context) : null;
            if (membership == null || membership.OrganizationID != campaign.AccountID || membership.AccountID != caller.AccountID ||
                membership.OrganizationStaffID != caller.AccountID || membership.Runway != runway || !active.Contains(membership.StatusState) ||
                (reporting ? membership.Privilege?.AccessReporting != true : membership.Privilege?.AccessDonation != true))
                throw ResponseStatusFactory.Forbidden("You do not have permission to access this campaign's additional information.");
            return campaign;
        }
    }
}
