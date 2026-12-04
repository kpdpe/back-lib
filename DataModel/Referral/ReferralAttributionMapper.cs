using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public static class ReferralAttributionMapper
    {
        public static ReferralAttributionDb ToAttribution(ReferralDb source)
        {
            if (source == null)
                return null;

            return new ReferralAttributionDb
            {
                AttributionID = source.ReferralID,
                ReferrerAccountID = source.ReferrerID,
                RefereeAccountID = source.RefereeID,
                RefereeName = source.RefereeName,
                RefereeSubscription = source.RefereeSubscription,
                ReferralCode = source.ReferralCode,
                ProgramID = source.ProgramID,
                ProgramName = source.ProgramName,
                IsActive = true,
                StartDate = source.CreateDate,
                EndDate = null,
                AttributionSource = ReferralAttributionSource.Import,
                CreateDate = source.CreateDate,
                LastUpdate = source.LastUpdate,
                Runway = source.Runway
            };
        }
    }
}
