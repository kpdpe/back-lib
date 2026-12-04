using System.Collections.Generic;
using ScanPay.DataModel.Model;

namespace ScanPay.DataModel.Model
{
    public static class StoreJourneyDefinition
    {
        public static readonly List<string>
            RequiredParameters =
                new()
                {
                    JourneyParameter.StoreName,
                    JourneyParameter.StorePurpose,
                    JourneyParameter.StoreAudience
                };
    }
}