using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public static class AuctionJourneyDefinition
    {
        public static readonly List<string>
            RequiredParameters =
                new()
                {
                    JourneyParameter.AuctionType,
                    JourneyParameter.GoalAmount,
                    JourneyParameter.AuctionDate,
                    JourneyParameter.AuctionAudience,
                    JourneyParameter.ItemCount
                };
    }
}
