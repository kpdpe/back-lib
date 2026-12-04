using ScanPay.DataModel.Model;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public class EventJourneyDefinition
    {
        public static readonly List<string> RequiredParameters =
            new()
            {
                JourneyParameter.EventFundraiserType,
                JourneyParameter.GoalAmount,
                JourneyParameter.EventDate,
                JourneyParameter.EventAudience,
                JourneyParameter.TicketPrice
            };
    }
}