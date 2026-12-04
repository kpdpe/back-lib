using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public static class AuctionItemJourneyDefinition
    {
        public static readonly List<string>
            RequiredParameters =
                new()
                {
                    JourneyParameter.AuctionItems
                };
    }
}
