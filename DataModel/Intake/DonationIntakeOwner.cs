using Amazon.Lambda.Core;
using ScanPay.Utility.Model;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    // Both Campaign and General Fund (Offering) records own donation intake settings.
    public sealed class DonationIntakeOwner
    {
        public string AccountID { get; }
        public string Runway { get; }

        private DonationIntakeOwner(string accountID, string runway)
        {
            AccountID = accountID;
            Runway = runway;
        }

        public static DonationIntakeOwner? FromRecords(CampaignDb? campaign, OfferingDb? offering)
        {
            if (campaign != null) return new DonationIntakeOwner(campaign.AccountID, campaign.Runway);
            if (offering != null) return new DonationIntakeOwner(offering.AccountID, offering.Runway);
            return null;
        }

        public static async Task<DonationIntakeOwner?> ReadAsync(string sourceID, ILambdaContext context)
        {
            var campaign = await DbCRUD<CampaignDb>.ReadAsync(sourceID, context);
            var offering = campaign == null ? await DbCRUD<OfferingDb>.ReadAsync(sourceID, context) : null;
            return FromRecords(campaign, offering);
        }
    }
}
