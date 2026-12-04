using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public static class RaffleJourneyDefinition
    {
        public static readonly List<string> RequiredParameters =
            new()
            {
                JourneyParameter.RafflePrize,
                JourneyParameter.GoalAmount,
                JourneyParameter.DrawingDate,
                JourneyParameter.TicketPrice,
                JourneyParameter.RaffleAudience
            };
    }
}
