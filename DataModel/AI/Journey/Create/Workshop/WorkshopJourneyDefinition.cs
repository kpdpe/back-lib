using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public static class WorkshopJourneyDefinition
    {
        public static readonly List<string>
            RequiredParameters =
                new()
                {
                    JourneyParameter.WorkshopTopic,
                    JourneyParameter.WorkshopDate,
                    JourneyParameter.TicketPrice,
                    JourneyParameter.WorkshopAudience
                };
    }
}
