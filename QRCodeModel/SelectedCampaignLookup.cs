using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using ScanPay.DataModel.Model;

[assembly: InternalsVisibleTo("SelectedCampaignLookupChecks")]

namespace ScanPay.QRCode.Model
{
    internal static class SelectedCampaignLookup
    {
        internal static async Task<CampaignInfo> ReadAsync(
            string organizationID,
            string campaignID,
            Func<string, Task<CampaignDb>> readCampaign,
            Func<string, Task<OfferingDb>> readOffering,
            Func<CampaignDb, Task<CampaignInfo>> mapCampaign,
            Func<string, Task<CampaignInfo>> mapOffering)
        {
            if (string.IsNullOrWhiteSpace(campaignID)) return null;

            var campaign = await readCampaign(campaignID);
            if (campaign != null)
            {
                if (!SameID(campaign.CampaignID, campaignID) ||
                    !OwnerMatches(organizationID, campaign.AccountID)) return null;
                return await mapCampaign(campaign);
            }

            var offering = await readOffering(campaignID);
            if (offering == null || !SameID(offering.OfferingID, campaignID) ||
                !OwnerMatches(organizationID, offering.AccountID)) return null;

            // The existing offering mapper resolves the organization's current General Fund.
            // Never substitute that fund for an unknown ID or a different offering.
            var result = await mapOffering(offering.AccountID);
            return result != null && SameID(result.QRCodeID, campaignID) &&
                SameID(result.OwnerID, offering.AccountID) ? result : null;
        }

        private static bool OwnerMatches(string expected, string actual) =>
            !string.IsNullOrWhiteSpace(actual) && (expected == null || SameID(expected, actual));

        private static bool SameID(string left, string right) =>
            !string.IsNullOrWhiteSpace(left) &&
            string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
    }
}
