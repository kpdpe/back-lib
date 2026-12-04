using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public static class RafflePrizeJourneyDefinition
    {
        public static readonly List<string>
            RequiredParameters =
                new()
                {
                    JourneyParameter.RafflePrizes
                };
    }
}
